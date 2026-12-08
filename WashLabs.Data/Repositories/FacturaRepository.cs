using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System.Data;
using WashLabs.Data.Context;
using WashLabs.Data.Entities;
using WashLabs.Data.Interfaces;
using WashLabs.Models.DTOs;

namespace WashLabs.Data.Repositories;

public sealed class FacturaRepository(WashLabsDbContext context) : IFacturaRepository
{
    public async Task<long?> EmitirAsync(EmitirFacturaDTO solicitud, int usuarioId, TipoCambioVentaDTO? tasa, CancellationToken ct)
    {
        if (solicitud.SolicitudId == Guid.Empty || solicitud.Lineas.Count is < 1 or > 50 ||
            solicitud.Lineas.Any(l => l.Cantidad < 0 || l.Cantidad > 99999999)) return null;
        var lineas = solicitud.Lineas.Where(l => l.Cantidad > 0).ToArray();
        if (lineas.Any(l => !PrecioValido(l.PrecioUnitario) || l.Observaciones?.Length > 700)) return null;
        var solicitaCanje = solicitud.VehiculoCanjeId.HasValue && !string.IsNullOrEmpty(solicitud.Recompensa);
        if (solicitaCanje && lineas.Any(l => l.PrecioUnitario.HasValue)) return null;
        if (lineas.Length == 0 && !(solicitaCanje && solicitud.Recompensa!.StartsWith("P:", StringComparison.Ordinal))
            || lineas.Select(l => l.Articulo).Distinct(StringComparer.Ordinal).Count() != lineas.Length) return null;

        async Task<long?> Emitida() => await Autorizadas(usuarioId)
            .Where(f => f.EmitidaPorUsuarioId == usuarioId && f.SolicitudEmisionId == solicitud.SolicitudId)
            .Select(f => (long?)f.FacturaId).SingleOrDefaultAsync(ct);

        try
        {
            await using var transaccion = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
            var anterior = await Emitida();
            if (anterior is not null) return anterior;
            if (!await context.Sucursales.AnyAsync(s => s.SucursalId == solicitud.SucursalId && s.Activa &&
                context.Usuarios.Any(u => u.UsuarioId == usuarioId && u.Activo &&
                    (u.Rol.Nombre == "Administrador" || u.Rol.Nombre == "Encargado" && u.SucursalId == s.SucursalId
                        || solicitaCanje && u.Rol.Nombre == "Cliente" && usuarioId == solicitud.ClienteId)), ct) ||
                !await context.Usuarios.AnyAsync(u => u.UsuarioId == solicitud.ClienteId && u.Activo && u.Rol.Nombre == "Cliente", ct))
                return null;
            if (solicitaCanje && usuarioId != solicitud.ClienteId)
                return null;

            var factura = new Factura
            {
                ClienteId = solicitud.ClienteId, SucursalId = solicitud.SucursalId, EmitidaPorUsuarioId = usuarioId,
                SolicitudEmisionId = solicitud.SolicitudId, TipoDocumento = "FACTURA", Fecha = DisponibilidadReserva.Ahora,
                TipoCambioVenta = tasa?.Valor, FechaTipoCambioVenta = tasa?.Fecha,
                EstadoFacturaId = await context.EstadosFactura.Where(e => e.Nombre == "Pendiente").Select(e => e.EstadoFacturaId).SingleAsync(ct)
            };
            foreach (var linea in lineas)
            {
                var partes = linea.Articulo?.Split(':', 2);
                if (partes is not { Length: 2 } || !int.TryParse(partes[1], out var id) || id <= 0 ||
                    linea.Articulo != $"{partes[0]}:{id}") return null;
                DetalleFactura? detalle = partes[0] switch
                {
                    "P" => await context.Productos.Where(p => p.ProductoId == id && p.Activo)
                        .Select(p => new DetalleFactura { TipoLinea = "P", ProductoId = id, Descripcion = p.Nombre, PrecioUnitario = p.Precio })
                        .SingleOrDefaultAsync(ct),
                    "S" => await context.SucursalServicios.Where(s => s.SucursalId == solicitud.SucursalId && s.ServicioId == id && s.Activo && s.Servicio.Activo)
                        .Select(s => new DetalleFactura { TipoLinea = "S", ServicioId = id, Descripcion = s.Servicio.Nombre,
                            PrecioUnitario = s.PrecioSucursal ?? s.Servicio.TarifaBase }).SingleOrDefaultAsync(ct),
                    _ => null
                };
                if (detalle is null || detalle.PrecioUnitario < 0) return null;
                detalle.PrecioUnitario = linea.PrecioUnitario ?? detalle.PrecioUnitario;
                detalle.Observaciones = LimpiarObservaciones(linea.Observaciones);
                detalle.Cantidad = linea.Cantidad;
                detalle.PorcentajeImpuesto = 13m;
                factura.DetallesFactura.Add(detalle);
            }
            if (solicitaCanje)
            {
                var canje = await CanjesFacturaRepository.PrepararAsync(context, factura, solicitud.VehiculoCanjeId!.Value,
                    solicitud.Recompensa!, null, ct);
                if (canje is null) return null;
                factura.CanjeSeleccionado = canje;
                CanjesFacturaRepository.Aplicar(canje, factura.DetallesFactura);
                if (canje.Beneficio <= 0 || !await CanjesFacturaRepository.ConsumirAsync(context, canje, null, ct)) return null;
            }
            var productos = factura.DetallesFactura.Count(d => d.TipoLinea == "P");
            factura.Origen = productos == factura.DetallesFactura.Count ? "PRODUCTOS" : productos > 0 ? "MIXTA" : "CITA";
            context.Facturas.Add(factura);
            await context.SaveChangesAsync(ct);
            await ActualizarTotalesAsync(context, factura, ct);
            if (solicitaCanje && factura.Total == 0)
                factura.EstadoFacturaId = await context.EstadosFactura.Where(e => e.Nombre == "Completada").Select(e => e.EstadoFacturaId).SingleAsync(ct);
            await context.SaveChangesAsync(ct);
            await transaccion.CommitAsync(ct);
            return factura.FacturaId;
        }
        catch (Exception ex) when (ex.GetBaseException() is SqlException { Number: 1205 or 2601 or 2627 or 8115 })
        {
            context.ChangeTracker.Clear();
            return await Emitida();
        }
    }

    public async Task<long?> ReservarPremioProformaAsync(int clienteId, int vehiculoId, int productoId, CancellationToken ct)
    {
        if (clienteId <= 0 || vehiculoId <= 0 || productoId <= 0) return null;
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        try
        {
            var bloqueada = await context.Vehiculos.Where(v => v.VehiculoId == vehiculoId && v.ClienteId == clienteId
                    && v.Activo && v.Cliente.Activo && v.Cliente.Rol.Nombre == "Cliente")
                .ExecuteUpdateAsync(s => s.SetProperty(v => v.Activo, v => v.Activo), ct);
            if (bloqueada != 1) return null;
            var proforma = await context.Facturas.Include(f => f.Cita).Include(f => f.EstadoFactura)
                .Include(f => f.DetallesFactura).Include(f => f.CanjeSeleccionado)
                .Where(f => f.ClienteId == clienteId && f.TipoDocumento == "PROFORMA" && f.EstadoFactura.Nombre == "Proforma"
                    && f.Cita != null && f.Cita.VehiculoId == vehiculoId
                    && (f.Cita.EstadoCita.Nombre == "Pendiente" || f.Cita.EstadoCita.Nombre == "Confirmada"
                        || f.Cita.EstadoCita.Nombre == "Reprogramada"))
                .OrderBy(f => f.Cita!.Fecha).ThenBy(f => f.Cita!.HoraInicio).ThenBy(f => f.FacturaId)
                .FirstOrDefaultAsync(ct);
            if (proforma is null || proforma.CanjeSeleccionado is not null) return null;
            var canje = await CanjesFacturaRepository.PrepararAsync(context, proforma, vehiculoId,
                $"P:{productoId}", null, ct);
            if (canje is null) return null;
            proforma.CanjeSeleccionado = canje;
            CanjesFacturaRepository.Aplicar(canje, proforma.DetallesFactura);
            await context.SaveChangesAsync(ct);
            await ActualizarTotalesAsync(context, proforma, ct);
            await context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return proforma.FacturaId;
        }
        catch (Exception ex) when (ex.GetBaseException() is SqlException { Number: 1205 or 2601 or 2627 or 8115 })
        {
            await transaction.RollbackAsync(CancellationToken.None);
            context.ChangeTracker.Clear();
            return null;
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            context.ChangeTracker.Clear();
            throw;
        }
    }
    private IQueryable<Factura> Autorizadas(int usuarioId) => context.Facturas.AsNoTracking()
        .Where(f => context.Usuarios.Any(u => u.UsuarioId == usuarioId && u.Activo
            && (u.Rol.Nombre == "Administrador" || u.Rol.Nombre == "Cliente" && f.ClienteId == u.UsuarioId
                || u.Rol.Nombre == "Encargado" && u.Sucursal != null && u.Sucursal.Activa && u.SucursalId == f.SucursalId)));

    public async Task<IReadOnlyList<MetodoCobroDTO>> MetodosCobroAsync(CancellationToken ct) =>
        await context.MetodosPago.AsNoTracking().Where(m => m.Activo &&
            (m.Nombre == "Efectivo" || m.Nombre == "Tarjeta" || m.Nombre == "SINPE"))
            .OrderBy(m => m.MetodoPagoId).Select(m => new MetodoCobroDTO(m.MetodoPagoId, m.Nombre)).ToListAsync(ct);

    public async Task<ResultadoCobroDTO> CobrarAsync(long id, int usuarioId, byte metodoId, decimal? recibido, CancellationToken ct)
    {
        var metodo = (await MetodosCobroAsync(ct)).SingleOrDefault(m => m.Id == metodoId);
        if (metodo is null) return new(false, Error: "Selecciona un método de pago activo.");
        var completada = await context.EstadosFactura.Where(e => e.Nombre == "Completada")
            .Select(e => (byte?)e.EstadoFacturaId).SingleOrDefaultAsync(ct);
        if (completada is null) return new(false, Error: "Falta el estado de factura completada.");
        await using var tx = await context.Database.BeginTransactionAsync(ct);
        var autorizada = Autorizadas(usuarioId).Where(f => f.FacturaId == id && f.TipoDocumento == "FACTURA"
            && context.Usuarios.Any(u => u.UsuarioId == usuarioId && u.Activo
                && (u.Rol.Nombre == "Administrador" || u.Rol.Nombre == "Encargado")));
        var cambiadas = await autorizada.Where(f => f.EstadoFactura.Nombre == "Pendiente")
            .ExecuteUpdateAsync(s => s.SetProperty(f => f.EstadoFacturaId, completada.Value), ct);
        if (cambiadas != 1) return new(false, Error: "La factura ya fue cobrada o no está disponible para cobrar.");
        var saldo = await autorizada.Select(f => f.Total - f.PagosFactura.Sum(p => p.Monto)).SingleAsync(ct);
        if (saldo <= 0) return new(false, Error: "La factura no tiene saldo pendiente.");
        if (metodo.Nombre == "Efectivo" && (recibido is null || recibido < saldo ||
            recibido > 9999999999999999.99m || decimal.Round(recibido.Value, 2) != recibido.Value))
            return new(false, Error: "Indica un monto recibido válido que cubra el saldo, con un máximo de dos decimales.");
        context.PagosFactura.Add(new PagoFactura { FacturaId = id, MetodoPagoId = metodoId,
            FechaPago = DisponibilidadReserva.Ahora, Monto = saldo,
            MontoRecibido = metodo.Nombre == "Efectivo" ? recibido : saldo,
            Vuelto = metodo.Nombre == "Efectivo" ? recibido!.Value - saldo : 0m });
        await context.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return new(true, metodo.Nombre == "Efectivo" ? recibido!.Value - saldo : null);
    }
    public async Task<IReadOnlyList<Factura>> ListarAsync(CancellationToken cancellationToken, int usuarioId) =>
        await Autorizadas(usuarioId).Include(f => f.Cliente).Include(f => f.EstadoFactura)
            .OrderByDescending(f => f.Fecha).ThenByDescending(f => f.FacturaId)
            .ToListAsync(cancellationToken);

    public Task<Factura?> ObtenerAsync(long id, CancellationToken cancellationToken, int usuarioId) =>
        Autorizadas(usuarioId).Include(f => f.Cliente).Include(f => f.Sucursal).Include(f => f.EmitidaPorUsuario).Include(f => f.CanjeSeleccionado)
            .Include(f => f.Cita).ThenInclude(c => c!.EstadoCita)
            .Include(f => f.EstadoFactura).Include(f => f.DetallesFactura)
            .Include(f => f.PagosFactura).ThenInclude(p => p.MetodoPago).AsSplitQuery()
            .SingleOrDefaultAsync(f => f.FacturaId == id, cancellationToken);

    public Task<string?> NombreNegocioAsync(CancellationToken ct) => context.ConfiguracionSistema.AsNoTracking()
        .Where(c => c.Activa).OrderBy(c => c.ConfiguracionSistemaId).Select(c => (string?)c.NombreNegocio).FirstOrDefaultAsync(ct);

    public async Task<HistorialFacturacionDTO> ConsultarAsync(FiltroFacturacionDTO filtro, int usuarioId, CancellationToken ct)
    {
        var query = Autorizadas(usuarioId);
        if (!string.IsNullOrEmpty(filtro.TipoDocumento)) query = query.Where(f => f.TipoDocumento == filtro.TipoDocumento);
        if (filtro.EstadoFacturaId.HasValue) query = query.Where(f => f.EstadoFacturaId == filtro.EstadoFacturaId);
        if (filtro.FechaInicial.HasValue)
        {
            var inicio = filtro.FechaInicial.Value.ToDateTime(TimeOnly.MinValue);
            query = query.Where(f => f.Fecha >= inicio);
        }
        if (filtro.FechaFinal.HasValue)
        {
            var fin = filtro.FechaFinal.Value.ToDateTime(TimeOnly.MaxValue);
            query = query.Where(f => f.Fecha <= fin);
        }
        if (!string.IsNullOrWhiteSpace(filtro.Cliente))
        {
            var cliente = filtro.Cliente.Trim();
            query = query.Where(f => f.Cliente.NombreCompleto.Contains(cliente)
                || f.Cliente.Identificacion != null && f.Cliente.Identificacion.Contains(cliente));
        }
        if (filtro.NumeroDocumento.HasValue) query = query.Where(f => f.FacturaId == filtro.NumeroDocumento);
        if (filtro.ReservaId.HasValue) query = query.Where(f => f.CitaId == filtro.ReservaId);
        if (!string.IsNullOrWhiteSpace(filtro.Encargado))
        {
            var encargado = filtro.Encargado.Trim();
            query = query.Where(f => f.EmitidaPorUsuario != null && f.EmitidaPorUsuario.NombreCompleto.Contains(encargado));
        }
        if (filtro.SucursalId.HasValue) query = query.Where(f => f.SucursalId == filtro.SucursalId);
        if (filtro.EstadoPago == "pendiente")
            query = query.Where(f => f.TipoDocumento == "FACTURA" && f.EstadoFactura.Nombre != "Anulada"
                && f.Total > f.PagosFactura.Sum(p => p.Monto));
        if (filtro.EstadoPago == "pagado")
            query = query.Where(f => f.TipoDocumento == "FACTURA" && f.EstadoFactura.Nombre != "Anulada"
                && f.PagosFactura.Sum(p => p.Monto) > 0 && f.Total <= f.PagosFactura.Sum(p => p.Monto));

        var resumen = await query.GroupBy(f => 1).Select(g => new ResumenFacturacionDTO(
            g.Count(f => f.TipoDocumento == "FACTURA"),
            g.Count(f => f.TipoDocumento == "PROFORMA" && f.EstadoFactura.Nombre == "Proforma"),
            g.Sum(f => f.TipoDocumento == "FACTURA" && f.EstadoFactura.Nombre != "Anulada" ? f.Total : 0m)))
            .SingleOrDefaultAsync(ct) ?? new ResumenFacturacionDTO(0, 0, 0m);
        var ordenadas = filtro.Orden switch
        {
            "antiguas" => query.OrderBy(f => f.Fecha).ThenBy(f => f.FacturaId),
            "mayor" => query.OrderByDescending(f => f.Total).ThenByDescending(f => f.Fecha).ThenByDescending(f => f.FacturaId),
            "menor" => query.OrderBy(f => f.Total).ThenByDescending(f => f.Fecha).ThenByDescending(f => f.FacturaId),
            _ => query.OrderByDescending(f => f.Fecha).ThenByDescending(f => f.FacturaId)
        };
        var documentos = await ordenadas.Select(f => new FacturaResumenDTO(f.FacturaId, f.Fecha,
            f.Cliente.NombreCompleto, f.Total, f.ClienteId, f.SucursalId, f.TipoDocumento, f.EstadoFactura.Nombre)).ToListAsync(ct);
        var opciones = await OpcionesAsync(usuarioId, ct);
        return opciones with { Documentos = documentos, Resumen = resumen };
    }

    public async Task<HistorialFacturacionDTO> OpcionesAsync(int usuarioId, CancellationToken ct)
    {
        var estados = await context.EstadosFactura.AsNoTracking().OrderBy(e => e.EstadoFacturaId)
            .Select(e => new EstadoFacturaOpcionDTO(e.EstadoFacturaId, e.Nombre)).ToListAsync(ct);
        var sucursales = await context.Sucursales.AsNoTracking().Where(s => context.Usuarios.Any(u =>
            u.UsuarioId == usuarioId && u.Activo && (u.Rol.Nombre == "Administrador"
                || u.Rol.Nombre == "Encargado" && u.SucursalId == s.SucursalId && s.Activa)))
            .OrderBy(s => s.Nombre).Select(s => new SucursalReservaDTO(s.SucursalId, s.Nombre)).ToListAsync(ct);
        return new([], new(0, 0, 0m), estados, sucursales);
    }

    internal static async Task ActualizarTotalesAsync(WashLabsDbContext db, Factura factura, CancellationToken ct)
    {
        var lineas = await db.DetallesFactura.AsNoTracking().Where(d => d.FacturaId == factura.FacturaId).ToListAsync(ct);
        factura.Subtotal = lineas.Sum(d => d.Subtotal ?? 0m);
        factura.Impuesto = lineas.Sum(d => d.Impuesto ?? 0m);
        factura.Total = factura.Subtotal + factura.Impuesto;
    }

    private static bool CantidadValida(decimal cantidad) => cantidad > 0 && cantidad <= 99999999m && decimal.Truncate(cantidad) == cantidad;

    private static bool PrecioValido(decimal? precio) => precio is null
        || precio > 0 && precio <= 9999999999999999.99m && decimal.Round(precio.Value, 2) == precio;
    private static string? LimpiarObservaciones(string? texto) => string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();

    public Task<bool> AgregarProductoAsync(long id, int productoId, decimal cantidad, int usuarioId, CancellationToken ct, decimal? precioUnitario = null, string? observaciones = null)
    {
        if (!CantidadValida(cantidad) || !PrecioValido(precioUnitario) || observaciones?.Length > 700) return Task.FromResult(false);
        var notas = LimpiarObservaciones(observaciones);
        return ModificarOrdenAsync(id, usuarioId, async (factura, token) =>
        {
            var producto = await context.Productos.AsNoTracking().SingleOrDefaultAsync(p => p.ProductoId == productoId && p.Activo, token);
            if (producto is null || producto.Precio < 0) return false;
            var detalles = context.DetallesFactura.Where(d => d.FacturaId == id && d.ProductoId == productoId);
            if (factura.CanjeSeleccionado is { Modo: "P" } canje)
                detalles = detalles.Where(d => canje.DetalleFacturaId.HasValue
                    ? d.DetalleFacturaId != canje.DetalleFacturaId.Value : d.Descuento == 0);
            var precio = precioUnitario ?? producto.Precio;
            if (await detalles.AnyAsync(d => d.Cantidad == cantidad && d.PrecioUnitario == precio && d.Observaciones == notas, token))
                return true;
            context.DetallesFactura.Add(new DetalleFactura { FacturaId = id, TipoLinea = "P", ProductoId = productoId,
                Descripcion = producto.Nombre, Cantidad = cantidad, PrecioUnitario = precio, Observaciones = notas, PorcentajeImpuesto = 13m });
            return true;
        }, ct);
    }

    public Task<bool> CambiarCantidadAsync(long id, long detalleId, decimal cantidad, int usuarioId, CancellationToken ct)
    {
        if (cantidad == 0) return QuitarProductoAsync(id, detalleId, usuarioId, ct);
        if (!CantidadValida(cantidad)) return Task.FromResult(false);
        return ModificarOrdenAsync(id, usuarioId, async (factura, token) =>
        {
            var linea = await LineasEditables(factura).SingleOrDefaultAsync(d => d.DetalleFacturaId == detalleId, token);
            if (linea is null || linea.PrecioUnitario < 0 ||
                factura.CanjeSeleccionado?.Modo != "D" && linea.Descuento > cantidad * linea.PrecioUnitario) return false;
            if (factura.CanjeSeleccionado?.Modo == "D") linea.Descuento = 0;
            linea.Cantidad = cantidad;
            return true;
        }, ct);
    }

    public Task<bool> QuitarProductoAsync(long id, long detalleId, int usuarioId, CancellationToken ct) =>
        ModificarOrdenAsync(id, usuarioId, async (factura, token) =>
        {
            if (detalleId <= 0) return false;
            if (factura.CanjeSeleccionado is { Estado: 0, Modo: "P" } canje && canje.DetalleFacturaId == detalleId)
            {
                var regalo = await context.DetallesFactura.Include(d => d.DetalleFacturaPersonalizacion)
                    .SingleOrDefaultAsync(d => d.FacturaId == id && d.DetalleFacturaId == detalleId, ct);
                if (regalo is null) return false;
                context.DetalleFacturaPersonalizacion.RemoveRange(regalo.DetalleFacturaPersonalizacion);
                canje.DetalleFacturaId = null;
                canje.DetallePremio = null;
                context.DetallesFactura.Remove(regalo);
                canje.Estado = 2;
                canje.Beneficio = 0;
                return true;
            }
            var linea = await LineasEditables(factura).Include(d => d.DetalleFacturaPersonalizacion)
                .SingleOrDefaultAsync(d => d.DetalleFacturaId == detalleId, token);
            if (linea is null) return !await context.DetallesFactura.AnyAsync(d => d.DetalleFacturaId == detalleId, token);
            context.DetalleFacturaPersonalizacion.RemoveRange(linea.DetalleFacturaPersonalizacion);
            context.DetallesFactura.Remove(linea);
            return true;
        }, ct);

    public Task<bool> AgregarServicioAsync(long id, int servicioId, decimal cantidad, int usuarioId, CancellationToken ct, string? observaciones = null)
    {
        if (!CantidadValida(cantidad) || observaciones?.Length > 700) return Task.FromResult(false);
        return ModificarOrdenAsync(id, usuarioId, async (factura, token) =>
        {
            var servicio = await context.SucursalServicios.AsNoTracking().Include(s => s.Servicio)
                .SingleOrDefaultAsync(s => s.SucursalId == factura.SucursalId && s.ServicioId == servicioId
                    && s.Activo && s.Servicio.Activo, token);
            if (servicio is null) return false;
            var precio = servicio.PrecioSucursal ?? servicio.Servicio.TarifaBase;
            if (precio < 0) return false;
            if (await context.DetallesFactura.AnyAsync(d => d.FacturaId == id && d.ServicioId == servicioId, token))
                return false;
            context.DetallesFactura.Add(new DetalleFactura { FacturaId = id, TipoLinea = "S", ServicioId = servicioId,
                Descripcion = servicio.Servicio.Nombre, Cantidad = cantidad, PrecioUnitario = precio,
                Observaciones = LimpiarObservaciones(observaciones), PorcentajeImpuesto = 13m });
            return true;
        }, ct);
    }

    private IQueryable<DetalleFactura> LineasEditables(Factura factura) => context.DetallesFactura
        .Where(d => d.FacturaId == factura.FacturaId &&
            (factura.CanjeSeleccionado == null || factura.CanjeSeleccionado.Modo != "P" ||
                (factura.CanjeSeleccionado.DetalleFacturaId.HasValue
                    ? factura.CanjeSeleccionado.DetalleFacturaId != d.DetalleFacturaId
                    : factura.CanjeSeleccionado.ProductoId != d.ProductoId || d.Descuento == 0)) &&
            (d.TipoLinea == "P" ||
            d.TipoLinea == "S" && !context.Citas.Any(c => c.CitaId == factura.CitaId && c.ServicioId == d.ServicioId)));

    private async Task<bool> ModificarOrdenAsync(long id, int usuarioId, Func<Factura, CancellationToken, Task<bool>> modificar, CancellationToken ct)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(ct);
        try
        {
            var citaId = await Autorizadas(usuarioId).Where(f => f.FacturaId == id).Select(f => f.CitaId).SingleOrDefaultAsync(ct);
            if (!citaId.HasValue) return false;
            var bloqueo = await context.Citas.Where(c => c.CitaId == citaId &&
                c.Sucursal.Activa && c.Cliente.Activo && c.Vehiculo.Activo && c.Vehiculo.ClienteId == c.ClienteId &&
                context.Facturas.Any(f => f.FacturaId == id && f.CitaId == c.CitaId && f.ClienteId == c.ClienteId && f.SucursalId == c.SucursalId) &&
                (c.EstadoCita.Nombre == "Pendiente" || c.EstadoCita.Nombre == "Confirmada" || c.EstadoCita.Nombre == "Reprogramada" || c.EstadoCita.Nombre == "En proceso")
                && context.Usuarios.Any(u => u.UsuarioId == usuarioId && u.Activo &&
                    (u.Rol.Nombre == "Administrador" || u.Rol.Nombre == "Encargado" && u.SucursalId == c.SucursalId && u.Sucursal!.Activa)))
                .ExecuteUpdateAsync(s => s.SetProperty(c => c.FechaActualizacion, c => c.FechaActualizacion), ct);
            if (bloqueo != 1) return false;
            var factura = await context.Facturas.Include(f => f.EstadoFactura).Include(f => f.CanjeSeleccionado).SingleAsync(f => f.FacturaId == id, ct);
            if (factura.TipoDocumento != "PROFORMA" || factura.EstadoFactura.Nombre != "Proforma" || !await modificar(factura, ct)) return false;
            await context.SaveChangesAsync(ct);
            factura.Origen = await context.DetallesFactura.AnyAsync(d => d.FacturaId == id && d.TipoLinea == "P", ct) ? "MIXTA" : "CITA";
            if (factura.CanjeSeleccionado is { Estado: 0 } canje)
            {
                var lineas = await context.DetallesFactura.Where(d => d.FacturaId == id).OrderBy(d => d.DetalleFacturaId).ToListAsync(ct);
                CanjesFacturaRepository.Aplicar(canje, lineas);
                await context.SaveChangesAsync(ct);
            }
            await ActualizarTotalesAsync(context, factura, ct);
            await context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return true;
        }
        catch (Exception ex) when (ex.GetBaseException() is SqlException { Number: 1205 or 2601 or 2627 or 8115 })
        {
            await transaction.RollbackAsync(CancellationToken.None);
            context.ChangeTracker.Clear();
            return false;
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            context.ChangeTracker.Clear();
            throw;
        }
    }
}
