namespace WashLabs.Models.DTOs;

public sealed record DatoDashboard(string Nombre, decimal Cantidad);
public sealed record DashboardDTO(DateOnly Fecha, IReadOnlyList<DatoDashboard> Productos,
    IReadOnlyList<DatoDashboard> Reservas)
{
    public IReadOnlyList<DatoDashboard> Servicios { get; init; } = [];
    public IReadOnlyList<DatoDashboard> ReservasPorSucursal { get; init; } = [];
}
