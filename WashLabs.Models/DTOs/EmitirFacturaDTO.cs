using System.ComponentModel.DataAnnotations;

namespace WashLabs.Models.DTOs;

public sealed class EmitirFacturaDTO
{
    public Guid SolicitudId { get; set; } = Guid.NewGuid();
    [Range(1, int.MaxValue)] public int SucursalId { get; set; }
    [Range(1, int.MaxValue)] public int ClienteId { get; set; }
    public List<LineaNuevaFacturaDTO> Lineas { get; set; } = [];
    public int? VehiculoCanjeId { get; set; }
    public string? Recompensa { get; set; }
}

public sealed class LineaNuevaFacturaDTO
{
    public string? Articulo { get; set; }
    public int Cantidad { get; set; } = 1;
    [Range(typeof(decimal), "0.01", "9999999999999999.99", ParseLimitsInInvariantCulture = true)]
    public decimal? PrecioUnitario { get; set; }
    [StringLength(700)] public string? Observaciones { get; set; }
}
