namespace WashLabs.Models.DTOs;

public sealed record FacturaResumenDTO(long FacturaId, DateTime Fecha, string Cliente, decimal Total, int ClienteId, int SucursalId, string TipoDocumento = "FACTURA", string Estado = "");
public sealed record FacturaLineaDTO(string Descripcion, string Tipo, decimal PrecioUnitario,
    decimal Cantidad, decimal Descuento, decimal Subtotal, decimal Impuesto = 0m, decimal Total = 0m,
    long DetalleFacturaId = 0, int? ProductoId = null, decimal PorcentajeImpuesto = 13m, bool Editable = false,
    bool EsPremioWashPoints = false);
public sealed record ImpuestoFacturaDTO(decimal Porcentaje, decimal Monto);
public sealed record MetodoCobroDTO(byte Id, string Nombre);
public sealed record ResultadoCobroDTO(bool Exito, decimal? Vuelto = null, string? Error = null);
public sealed record FacturaDTO(long FacturaId, DateTime Fecha, int ClienteId, string Cliente,
    SucursalDTO Sucursal, string Estado, IReadOnlyList<FacturaLineaDTO> Lineas,
    decimal Subtotal, IReadOnlyList<ImpuestoFacturaDTO> Impuestos, decimal Total, string? IdentificacionCliente,
    string TipoDocumento = "FACTURA", long? CitaId = null, bool PermiteProductos = false, string? NombreNegocio = null, decimal MontoPagado = 0m,
    string? CorreoCliente = null, TipoCambioVentaDTO? TipoCambio = null, string? Encargado = null,
    bool TieneCanjeWashPoints = false)
{
    public decimal? BeneficioWashPoints { get; init; }
    public string? ModoCanjeWashPoints { get; init; }
    public bool CanjeWashPointsLiberado { get; init; }
    public IReadOnlyList<string> MetodosPago { get; init; } = [];
}
