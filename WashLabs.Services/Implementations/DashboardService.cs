using WashLabs.Data.Repositories;
using WashLabs.Models.DTOs;
using WashLabs.Services.Mappers;

namespace WashLabs.Services.Implementations;

public sealed class DashboardService(DashboardRepository repositorio)
{
    public async Task<DashboardDTO?> ObtenerAsync(int usuarioId, CancellationToken ct)
    {
        var datos = await repositorio.ObtenerAsync(usuarioId, DateOnly.FromDateTime(DisponibilidadReserva.Ahora), ct);
        return datos is null ? null : datos with
        {
            Productos = datos.Productos.Select(p => p with { Nombre = NombreCatalogo.ParaMostrar(p.Nombre) }).ToArray(),
            Servicios = datos.Servicios.Select(s => s with { Nombre = NombreCatalogo.ParaMostrar(s.Nombre) }).ToArray()
        };
    }
}
