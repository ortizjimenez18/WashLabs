using System.ComponentModel.DataAnnotations.Schema;

namespace WashLabs.Data.Entities;

[Table("CanjesFacturaWashPoints", Schema = "dbo")]
public sealed class CanjeFacturaWashPoints
{
    public long FacturaId { get; set; }
    public long TarjetaWashPointsId { get; set; }
    public long? DetalleFacturaId { get; set; }
    public int Ciclo { get; set; }
    public string Modo { get; set; } = null!;
    public int? ProductoId { get; set; }
    public int? ServicioId { get; set; }
    public byte Estado { get; set; }
    public decimal Beneficio { get; set; }
    public DetalleFactura? DetallePremio { get; set; }
}
