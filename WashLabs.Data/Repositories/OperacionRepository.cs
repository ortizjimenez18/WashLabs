using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using WashLabs.Data.Context;
using WashLabs.Data.Entities;
using WashLabs.Data.Interfaces;
using WashLabs.Models.DTOs;

namespace WashLabs.Data.Repositories;

public sealed class OperacionRepository(WashLabsDbContext context) : IOperacionRepository
{
    public async Task<IReadOnlyList<Usuario>> ClientesAsync(CancellationToken ct) =>
        await context.Usuarios.AsNoTracking().Where(u => u.Activo && u.Rol.Nombre == "Cliente")
            .OrderBy(u => u.NombreCompleto).ToListAsync(ct);

    public async Task<IReadOnlyList<Vehiculo>> VehiculosAsync(CancellationToken ct, int? clienteId = null) =>
        await context.Vehiculos.AsNoTracking().Where(v => v.Activo && v.Cliente.Activo
            && (!clienteId.HasValue || v.ClienteId == clienteId.Value)).Include(v => v.Cliente)
            .Include(v => v.TarjetasWashPoints).ThenInclude(t => t!.MovimientosWashPoints)
            .Include(v => v.TarjetasWashPoints).ThenInclude(t => t!.RecompensasWashPoints)
            .OrderBy(v => v.Matricula).AsSplitQuery().ToListAsync(ct);

    public async Task<string?> RegistrarVehiculoAsync(Vehiculo vehiculo, CancellationToken ct)
    {
        if (!await context.Usuarios.AnyAsync(u => u.UsuarioId == vehiculo.ClienteId && u.Activo && u.Rol.Nombre == "Cliente", ct))
            return "El cliente seleccionado no está disponible.";
        if (await context.Vehiculos.AnyAsync(v => v.Matricula == vehiculo.Matricula, ct))
            return "La matrícula ya está registrada.";
        context.Vehiculos.Add(vehiculo);
        try { await context.SaveChangesAsync(ct); }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        { context.Entry(vehiculo).State = EntityState.Detached; return "La matrícula ya está registrada."; }
        return null;
    }

    public Task<Vehiculo?> VehiculoAsync(int id, int? clienteId, CancellationToken ct) =>
        context.Vehiculos.AsNoTracking().Include(v => v.Cliente).SingleOrDefaultAsync(v =>
            v.VehiculoId == id && v.Activo && v.Cliente.Activo
            && (!clienteId.HasValue || v.ClienteId == clienteId.Value), ct);

    public async Task<string?> EditarVehiculoAsync(Vehiculo vehiculo, int? clienteId, CancellationToken ct)
    {
        var actual = await context.Vehiculos.SingleOrDefaultAsync(v => v.VehiculoId == vehiculo.VehiculoId
            && v.Activo && v.Cliente.Activo && (!clienteId.HasValue || v.ClienteId == clienteId.Value), ct);
        if (actual is null) return "El vehículo no está disponible.";
        if (await context.Vehiculos.AnyAsync(v => v.VehiculoId != actual.VehiculoId && v.Matricula == vehiculo.Matricula, ct))
            return "La matrícula ya está registrada.";
        actual.Matricula = vehiculo.Matricula;
        if (!string.Equals(actual.Marca.Trim(), vehiculo.Marca, StringComparison.Ordinal))
            actual.Marca = vehiculo.Marca;
        actual.Modelo = vehiculo.Modelo;
        actual.Anio = vehiculo.Anio;
        actual.Color = vehiculo.Color;
        actual.CategoriaTamano = vehiculo.CategoriaTamano;
        try { await context.SaveChangesAsync(ct); }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        { context.Entry(actual).State = EntityState.Detached; return "La matrícula ya está registrada."; }
        return null;
    }

    public Task<ConfiguracionWashPoints?> ConfiguracionPuntosAsync(CancellationToken ct) =>
        context.ConfiguracionWashPoints.AsNoTracking().Where(c => c.Activa)
            .OrderBy(c => c.ConfiguracionWashPointsId).FirstOrDefaultAsync(ct);

    internal static IQueryable<Cita> CitasConCanjeReservado(WashLabsDbContext db) =>
        db.Citas.Where(c => c.Facturas != null && c.Facturas.TipoDocumento == "PROFORMA"
            && c.Facturas.Observaciones == CanjeWashPoints.Concepto
            && (c.EstadoCita.Nombre == "Pendiente" || c.EstadoCita.Nombre == "Confirmada"
                || c.EstadoCita.Nombre == "Reprogramada" || c.EstadoCita.Nombre == "En proceso"));

    public async Task<IReadOnlyList<int>> VehiculosConCanjeReservadoAsync(int? clienteId, CancellationToken ct) =>
        await context.Citas.Where(c => (!clienteId.HasValue || c.ClienteId == clienteId.Value)
            && (CitasConCanjeReservado(context).Any(legado => legado.CitaId == c.CitaId)
                || c.Facturas != null && c.Facturas.CanjeSeleccionado != null && c.Facturas.CanjeSeleccionado.Estado == 0))
            .Select(c => c.VehiculoId).Distinct().ToListAsync(ct);

    public async Task<IReadOnlyList<CategoriaAsistente>> CategoriasAsistenteAsync(CancellationToken ct) =>
        await context.CategoriasAsistente.AsNoTracking().Where(c => c.Activa)
            .Include(c => c.PreguntasAsistente.Where(p => p.Activa && p.EsInicial))
            .OrderBy(c => c.Orden).ThenBy(c => c.CategoriaAsistenteId).ToListAsync(ct);

    public Task<PreguntaAsistente?> PreguntaAsync(int id, CancellationToken ct) =>
        context.PreguntasAsistente.AsNoTracking().Include(p => p.CategoriaAsistente)
            .Include(p => p.OpcionesAsistentePreguntaAsistente.Where(o => o.Activa))
            .SingleOrDefaultAsync(p => p.PreguntaAsistenteId == id && p.Activa && p.CategoriaAsistente.Activa, ct);

    public async Task<bool> CompletarCitaAsync(long id, int encargadoId, CancellationToken ct, TipoCambioVentaDTO? tipoCambio = null)
    {
        var estado = await context.EstadosCita.Where(e => e.Nombre == "Completada").Select(e => (byte?)e.EstadoCitaId).SingleOrDefaultAsync(ct);
        if (estado is null) return false;
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);
        try
        {
            // El bloqueo se obtiene antes de leer la tarjeta: serializa citas del mismo vehículo.
            var citas = context.Citas.Where(c => c.CitaId == id && context.Usuarios.Any(u =>
                u.UsuarioId == encargadoId && u.Activo && (u.Rol.Nombre == "Administrador"
                || u.Rol.Nombre == "Encargado" && u.Sucursal != null && u.Sucursal.Activa && u.SucursalId == c.SucursalId))
                && c.Cliente.Activo && c.Vehiculo.Activo && c.Vehiculo.ClienteId == c.ClienteId && c.Sucursal.Activa);
            var cambiadas = await citas.Where(c => c.EstadoCita.Nombre == "Pendiente" || c.EstadoCita.Nombre == "Confirmada"
                || c.EstadoCita.Nombre == "Reprogramada" || c.EstadoCita.Nombre == "En proceso").ExecuteUpdateAsync(s => s
                    .SetProperty(c => c.EstadoCitaId, estado.Value).SetProperty(c => c.FechaActualizacion, DisponibilidadReserva.Ahora), ct);
            if (cambiadas == 0)
                return await citas.AnyAsync(c => c.EstadoCitaId == estado.Value
                    && context.Facturas.Any(f => f.CitaId == id && f.TipoDocumento == "FACTURA"), ct);
            var cita = await citas.AsNoTracking().SingleAsync(ct);
            var factura = await context.Facturas.Include(f => f.DetallesFactura).Include(f => f.EstadoFactura).Include(f => f.CanjeSeleccionado)
                .SingleOrDefaultAsync(f => f.CitaId == id, ct);
            if (factura is null || factura.TipoDocumento != "PROFORMA" || factura.EstadoFactura.Nombre != "Proforma"
                || factura.ClienteId != cita.ClienteId || factura.SucursalId != cita.SucursalId
                || !factura.DetallesFactura.Any(d => d.TipoLinea == "S" && d.ServicioId == cita.ServicioId))
            {
                await transaction.RollbackAsync(ct);
                return false;
            }
            var canje = factura.Observaciones == CanjeWashPoints.Concepto || factura.CanjeSeleccionado is not null;
            await FacturaRepository.ActualizarTotalesAsync(context, factura, ct);
            var estadoFactura = canje && factura.Total == 0m ? "Completada" : "Pendiente";
            factura.EstadoFacturaId = await context.EstadosFactura.Where(e => e.Nombre == estadoFactura)
                .Select(e => e.EstadoFacturaId).SingleAsync(ct);
            factura.TipoDocumento = "FACTURA";
            factura.Fecha = DisponibilidadReserva.Ahora;
            factura.EmitidaPorUsuarioId = encargadoId;
            factura.TipoCambioVenta = tipoCambio?.Valor;
            factura.FechaTipoCambioVenta = tipoCambio?.Fecha;
            if (factura.CanjeSeleccionado is { } seleccion)
            {
                await context.Vehiculos.Where(v => v.VehiculoId == cita.VehiculoId)
                    .ExecuteUpdateAsync(s => s.SetProperty(v => v.Activo, v => v.Activo), ct);
                if (!await CanjesFacturaRepository.ConsumirAsync(context, seleccion, id, ct)) return false;
            }
            else if (canje)
            {
                await context.Vehiculos.Where(v => v.VehiculoId == cita.VehiculoId)
                    .ExecuteUpdateAsync(s => s.SetProperty(v => v.Activo, v => v.Activo), ct);
                var tarjeta = await context.TarjetasWashPoints.SingleOrDefaultAsync(t => t.VehiculoId == cita.VehiculoId, ct);
                if (tarjeta is null) return false;
                var configuracion = await ConfiguracionPuntosAsync(ct);
                var meta = configuracion?.MetaLavados ?? CanjeWashPoints.Meta;
                await CanjesFacturaRepository.AsegurarRecompensasAsync(context, tarjeta, meta,
                    configuracion?.DescripcionRecompensa ?? CanjeWashPoints.Servicio, ct);
                var recompensa = await context.RecompensasWashPoints.Where(r => r.TarjetaWashPointsId == tarjeta.TarjetaWashPointsId
                    && r.Estado == "DISPONIBLE").OrderBy(r => r.Ciclo).FirstOrDefaultAsync(ct);
                if (recompensa is null) return false;
                recompensa.Estado = "CANJEADA";
                recompensa.FechaCanje = DisponibilidadReserva.Ahora;
                tarjeta.RecompensaDisponible = await context.RecompensasWashPoints.AnyAsync(r => r.TarjetaWashPointsId == tarjeta.TarjetaWashPointsId
                    && r.Estado == "DISPONIBLE" && r.Ciclo != recompensa.Ciclo, ct);
                tarjeta.FechaActualizacion = DisponibilidadReserva.Ahora;
                context.MovimientosWashPoints.Add(new MovimientoWashPoints
                {
                    TarjetaWashPointsId = tarjeta.TarjetaWashPointsId, CitaId = id, Ciclo = recompensa.Ciclo,
                    TipoMovimiento = "CANJE", Cantidad = -meta, Descripcion = CanjeWashPoints.Concepto,
                    Fecha = DisponibilidadReserva.Ahora
                });
            }
            else if (!await context.MovimientosWashPoints.AnyAsync(m => m.CitaId == id && m.TipoMovimiento == "ACUMULA", ct))
            {
                // UPDATE toma un bloqueo exclusivo incluso si la tarjeta todavía no existe.
                await context.Vehiculos.Where(v => v.VehiculoId == cita.VehiculoId)
                    .ExecuteUpdateAsync(s => s.SetProperty(v => v.Activo, v => v.Activo), ct);
                var tarjeta = await context.TarjetasWashPoints.SingleOrDefaultAsync(t => t.VehiculoId == cita.VehiculoId, ct);
                if (tarjeta is null)
                {
                    tarjeta = new TarjetaWashPoints { VehiculoId = cita.VehiculoId, CicloActual = 1 };
                    context.TarjetasWashPoints.Add(tarjeta);
                }
                var configuracion = await ConfiguracionPuntosAsync(ct);
                tarjeta.LavadosAcumulados = checked(tarjeta.LavadosAcumulados + 1);
                context.MovimientosWashPoints.Add(new MovimientoWashPoints {
                    TarjetaWashPoints = tarjeta, CitaId = id, TipoMovimiento = "ACUMULA", Cantidad = 1,
                    Ciclo = tarjeta.CicloActual, Descripcion = "Lavado por cita completada" });
                if (configuracion is not null)
                    await CanjesFacturaRepository.AsegurarRecompensasAsync(context, tarjeta, configuracion.MetaLavados,
                        configuracion.DescripcionRecompensa, ct);
                else tarjeta.RecompensaDisponible = false;
                tarjeta.FechaActualizacion = DisponibilidadReserva.Ahora;
            }
            await context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return true;
        }
        catch (Exception ex) when (ex.GetBaseException() is SqlException { Number: 1205 or 2601 or 2627 })
        {
            await transaction.RollbackAsync(ct);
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

    public async Task<bool> AsignarVehiculoAsync(long citaId, int vehiculoId, int encargadoId, CancellationToken ct)
    {
        var cambiadas = await context.Citas.Where(c => c.CitaId == citaId && c.Cliente.Activo
            && (c.VehiculoId == vehiculoId || c.Facturas == null || c.Facturas.Observaciones != CanjeWashPoints.Concepto
                && c.Facturas.CanjeSeleccionado == null)
            && (c.EstadoCita.Nombre == "Pendiente" || c.EstadoCita.Nombre == "Confirmada" || c.EstadoCita.Nombre == "Reprogramada")
            && context.Usuarios.Any(u => u.UsuarioId == encargadoId && u.Activo && (u.Rol.Nombre == "Administrador"
                || u.Rol.Nombre == "Encargado" && u.Sucursal != null && u.Sucursal.Activa && u.SucursalId == c.SucursalId))
            && context.Vehiculos.Any(v => v.VehiculoId == vehiculoId && v.Activo && v.ClienteId == c.ClienteId))
            .ExecuteUpdateAsync(s => s.SetProperty(c => c.VehiculoId, vehiculoId), ct);
        return cambiadas == 1;
    }

    public async Task<bool> CancelarCitaAsync(long id, int usuarioId, CancellationToken ct)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(ct);
        try
        {
            var estado = await context.EstadosCita.Where(e => e.Nombre == "Cancelada").Select(e => e.EstadoCitaId).SingleAsync(ct);
            var ahora = DisponibilidadReserva.Ahora;
            var limiteCliente = DisponibilidadReserva.LimiteCancelacion(ahora, cliente: true);
            var limiteEncargado = DisponibilidadReserva.LimiteCancelacion(ahora, cliente: false);
            var fechaCliente = DateOnly.FromDateTime(limiteCliente);
            var horaCliente = TimeOnly.FromDateTime(limiteCliente);
            var fechaEncargado = DateOnly.FromDateTime(limiteEncargado);
            var horaEncargado = TimeOnly.FromDateTime(limiteEncargado);
            var citas = context.Citas.Where(c => c.CitaId == id && context.Usuarios.Any(u => u.UsuarioId == usuarioId && u.Activo
                && (u.Rol.Nombre == "Cliente" && u.UsuarioId == c.ClienteId &&
                    (c.Fecha > fechaCliente || c.Fecha == fechaCliente && c.HoraInicio >= horaCliente)
                    || u.Rol.Nombre == "Encargado" && u.SucursalId == c.SucursalId && u.Sucursal!.Activa &&
                    (c.Fecha > fechaEncargado || c.Fecha == fechaEncargado && c.HoraInicio >= horaEncargado))));
            var cambiadas = await citas.Where(c => c.EstadoCita.Nombre == "Pendiente" || c.EstadoCita.Nombre == "Confirmada"
                || c.EstadoCita.Nombre == "Reprogramada").ExecuteUpdateAsync(s => s.SetProperty(c => c.EstadoCitaId, estado)
                    .SetProperty(c => c.FechaActualizacion, ahora), ct);
            if (cambiadas == 0) return await citas.AnyAsync(c => c.EstadoCitaId == estado, ct);
            var factura = await context.Facturas.Include(f => f.CanjeSeleccionado).SingleOrDefaultAsync(f => f.CitaId == id, ct);
            if (factura is not null)
            {
                if (factura.TipoDocumento != "PROFORMA") return false;
                if (factura.CanjeSeleccionado is { Estado: 0 } canje) canje.Estado = 2;
                factura.EstadoFacturaId = await context.EstadosFactura.Where(e => e.Nombre == "Anulada").Select(e => e.EstadoFacturaId).SingleAsync(ct);
            }
            await context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return true;
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            context.ChangeTracker.Clear();
            throw;
        }
    }
}
