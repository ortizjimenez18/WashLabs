using Microsoft.EntityFrameworkCore;
using WashLabs.Data.Context;
using WashLabs.Models.DTOs;

namespace WashLabs.Data.Repositories;

public sealed class DashboardRepository(WashLabsDbContext context)
{
    public async Task<DashboardDTO?> ObtenerAsync(int usuarioId, DateOnly fecha, CancellationToken ct)
    {
        var usuario = await context.Usuarios.AsNoTracking()
            .Where(u => u.UsuarioId == usuarioId && u.Activo)
            .Select(u => new { Rol = u.Rol.Nombre, u.SucursalId, SucursalActiva = u.Sucursal != null && u.Sucursal.Activa })
            .SingleOrDefaultAsync(ct);
        if (usuario is null || usuario.Rol != "Administrador" &&
            (usuario.Rol != "Encargado" || !usuario.SucursalActiva)) return null;

        var citas = context.Citas.AsNoTracking().Where(c => c.Fecha == fecha);
        var ventas = VentasConsulta.Lineas(context);
        if (usuario.Rol == "Encargado")
        {
            ventas = ventas.Where(l => l.Factura.SucursalId == usuario.SucursalId);
            citas = citas.Where(c => c.SucursalId == usuario.SucursalId);
        }

        var productos = await (
            from linea in ventas
            where linea.ProductoId != null
            group linea by new { linea.ProductoId, linea.Producto!.Nombre } into producto
            select new { producto.Key.ProductoId, producto.Key.Nombre, Unidades = producto.Sum(l => l.Cantidad) })
            .OrderByDescending(p => p.Unidades).ThenBy(p => p.ProductoId).Take(3)
            .Select(p => new DatoDashboard(p.Nombre, p.Unidades)).ToListAsync(ct);

        var reservas = await citas.GroupBy(c => new { c.EstadoCitaId, c.EstadoCita.Nombre })
            .OrderBy(g => g.Key.EstadoCitaId)
            .Select(g => new DatoDashboard(g.Key.Nombre, g.Count())).ToListAsync(ct);

        var estados = new[] { "Pendiente", "Confirmada", "En proceso", "Reprogramada", "Completada", "Cancelada", "No asistió" };
        var porEstado = estados.Select(e => reservas.FirstOrDefault(r => r.Nombre == e) ?? new DatoDashboard(e, 0))
            .Concat(reservas.Where(r => !estados.Contains(r.Nombre))).ToArray();
        var datos = new DashboardDTO(fecha, productos, porEstado);
        if (usuario.Rol != "Administrador") return datos;

        var servicios = await ventas.Where(l => l.ServicioId != null)
            .GroupBy(l => new { l.ServicioId, l.Servicio!.Nombre })
            .Select(g => new { g.Key.ServicioId, g.Key.Nombre, Unidades = g.Sum(l => l.Cantidad) })
            .OrderByDescending(s => s.Unidades).ThenBy(s => s.ServicioId).Take(3)
            .Select(s => new DatoDashboard(s.Nombre, s.Unidades)).ToListAsync(ct);
        var sucursales = await context.Sucursales.AsNoTracking().Where(s => s.Activa || citas.Any(c => c.SucursalId == s.SucursalId))
            .OrderBy(s => s.Nombre).Select(s => new DatoDashboard(s.Nombre, citas.Count(c => c.SucursalId == s.SucursalId))).ToListAsync(ct);
        return datos with { Servicios = servicios, ReservasPorSucursal = sucursales };
    }
}
