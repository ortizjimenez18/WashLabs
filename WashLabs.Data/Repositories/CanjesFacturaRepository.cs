using Microsoft.EntityFrameworkCore;
using WashLabs.Data.Context;
using WashLabs.Data.Entities;
using WashLabs.Models.DTOs;

namespace WashLabs.Data.Repositories;

internal static class CanjesFacturaRepository
{
    internal static async Task<CanjeFacturaWashPoints?> PrepararAsync(
        WashLabsDbContext db, Factura factura, int vehiculoId, string eleccion, int? servicioReservado, CancellationToken ct)
    {
        if (await db.Vehiculos.Where(v => v.VehiculoId == vehiculoId && v.ClienteId == factura.ClienteId && v.Activo)
                .ExecuteUpdateAsync(s => s.SetProperty(v => v.Activo, v => v.Activo), ct) != 1)
            return null;
        var tarjeta = await db.TarjetasWashPoints.SingleOrDefaultAsync(t => t.VehiculoId == vehiculoId, ct);
        if (tarjeta is null || await OperacionRepository.CitasConCanjeReservado(db).AnyAsync(c => c.VehiculoId == vehiculoId, ct)) return null;
        var configuracion = await db.ConfiguracionWashPoints.AsNoTracking().Where(c => c.Activa)
            .OrderBy(c => c.ConfiguracionWashPointsId).FirstOrDefaultAsync(ct);
        if (configuracion is null) return null;
        await AsegurarRecompensasAsync(db, tarjeta, configuracion.MetaLavados, configuracion.DescripcionRecompensa, ct);
        var recompensa = await db.RecompensasWashPoints.Where(r => r.TarjetaWashPointsId == tarjeta.TarjetaWashPointsId
                && r.Estado == "DISPONIBLE").OrderBy(r => r.Ciclo).FirstOrDefaultAsync(ct);
        if (recompensa is null || await db.CanjesFacturaWashPoints.AnyAsync(c => c.TarjetaWashPointsId == tarjeta.TarjetaWashPointsId
            && c.Ciclo == recompensa.Ciclo && c.Estado < 2, ct)) return null;

        var canje = new CanjeFacturaWashPoints { TarjetaWashPointsId = tarjeta.TarjetaWashPointsId, Ciclo = recompensa.Ciclo };
        if (eleccion == "D")
        {
            canje.Modo = "D";
            return canje;
        }

        var partes = eleccion.Split(':');
        if (partes.Length != 2 || !int.TryParse(partes[1], out var id) || id < 1 || eleccion != $"{partes[0]}:{id}")
            return null;

        if (partes[0] == "S" && servicioReservado == id && factura.DetallesFactura.SingleOrDefault(l => l.ServicioId == id) is { } servicio &&
            servicio.PrecioUnitario is > 0 and <= CanjeWashPoints.Limite)
        {
            canje.Modo = "S";
            canje.ServicioId = id;
            canje.DetallePremio = servicio;
            return canje;
        }

        if (partes[0] != "P") return null;
        var producto = await db.Productos.AsNoTracking().SingleOrDefaultAsync(p => p.ProductoId == id && p.Activo
            && p.Precio > 0 && p.Precio <= CanjeWashPoints.Limite, ct);
        if (producto is null) return null;
        canje.Modo = "P";
        canje.ProductoId = id;
        var lineaPremio = new DetalleFactura { TipoLinea = "P", ProductoId = id, Descripcion = producto.Nombre,
            Cantidad = 1, PrecioUnitario = producto.Precio, PorcentajeImpuesto = 13m };
        canje.DetallePremio = lineaPremio;
        factura.DetallesFactura.Add(lineaPremio);
        return canje;
    }

    internal static void Aplicar(CanjeFacturaWashPoints canje, IEnumerable<DetalleFactura> lineas)
    {
        var restante = CanjeWashPoints.Limite;
        var beneficio = 0m;
        foreach (var linea in lineas)
        {
            var neto = linea.Cantidad * linea.PrecioUnitario;
            if (canje.Modo == "D")
                linea.Descuento = neto - CanjeWashPoints.NetoConDescuento(neto, linea.PorcentajeImpuesto, restante);
            else
            {
                var esPremio = canje.DetalleFacturaId.HasValue
                    ? linea.DetalleFacturaId == canje.DetalleFacturaId.Value
                    : canje.DetallePremio is not null
                        ? ReferenceEquals(linea, canje.DetallePremio)
                        : canje.ProductoId.HasValue && linea.ProductoId == canje.ProductoId
                            || canje.ServicioId.HasValue && linea.ServicioId == canje.ServicioId;
                linea.Descuento = esPremio ? Math.Min(linea.PrecioUnitario, neto) : 0m;
            }

            var ahorro = CanjeWashPoints.TotalLinea(neto, linea.PorcentajeImpuesto)
                - CanjeWashPoints.TotalLinea(neto - linea.Descuento, linea.PorcentajeImpuesto);
            beneficio += ahorro;
            restante -= ahorro;
        }
        canje.Beneficio = beneficio;
    }

    internal static async Task<bool> ConsumirAsync(WashLabsDbContext db, CanjeFacturaWashPoints canje, long? citaId, CancellationToken ct)
    {
        var tarjeta = await db.TarjetasWashPoints.SingleAsync(t => t.TarjetaWashPointsId == canje.TarjetaWashPointsId, ct);
        var recompensa = await db.RecompensasWashPoints.SingleOrDefaultAsync(r => r.TarjetaWashPointsId == canje.TarjetaWashPointsId
            && r.Ciclo == canje.Ciclo && r.Estado == "DISPONIBLE", ct);
        if (canje.Estado != 0 || recompensa is null) return false;
        recompensa.Estado = "CANJEADA";
        recompensa.FechaCanje = DisponibilidadReserva.Ahora;
        tarjeta.RecompensaDisponible = await db.RecompensasWashPoints.AnyAsync(r => r.TarjetaWashPointsId == tarjeta.TarjetaWashPointsId
            && r.Estado == "DISPONIBLE" && r.Ciclo != canje.Ciclo, ct)
            || db.RecompensasWashPoints.Local.Any(r => r.TarjetaWashPointsId == tarjeta.TarjetaWashPointsId
                && r.Estado == "DISPONIBLE" && r.Ciclo != canje.Ciclo);
        tarjeta.FechaActualizacion = DisponibilidadReserva.Ahora;
        canje.Estado = 1;
        db.MovimientosWashPoints.Add(new MovimientoWashPoints
        {
            TarjetaWashPointsId = tarjeta.TarjetaWashPointsId, CitaId = citaId, Ciclo = canje.Ciclo,
            TipoMovimiento = "CANJE", Cantidad = -CanjeWashPoints.Meta,
            Descripcion = CanjeWashPoints.Concepto, Fecha = DisponibilidadReserva.Ahora
        });
        return true;
    }

    internal static async Task AsegurarRecompensasAsync(WashLabsDbContext db, TarjetaWashPoints tarjeta,
        int meta, string descripcion, CancellationToken ct)
    {
        while (tarjeta.LavadosAcumulados >= meta)
        {
            var ciclo = tarjeta.CicloActual;
            if (!await db.RecompensasWashPoints.AnyAsync(r => r.TarjetaWashPointsId == tarjeta.TarjetaWashPointsId
                && r.Ciclo == ciclo, ct))
                db.RecompensasWashPoints.Add(new RecompensaWashPoints
                {
                    TarjetaWashPoints = tarjeta,
                    Ciclo = ciclo,
                    Descripcion = descripcion,
                    Estado = "DISPONIBLE",
                    FechaGeneracion = DisponibilidadReserva.Ahora
                });
            tarjeta.LavadosAcumulados -= meta;
            tarjeta.CicloActual = checked(ciclo + 1);
        }
        tarjeta.RecompensaDisponible = await db.RecompensasWashPoints.AnyAsync(r => r.TarjetaWashPointsId == tarjeta.TarjetaWashPointsId
            && r.Estado == "DISPONIBLE", ct)
            || db.RecompensasWashPoints.Local.Any(r => ReferenceEquals(r.TarjetaWashPoints, tarjeta)
                && r.Estado == "DISPONIBLE");
    }
}
