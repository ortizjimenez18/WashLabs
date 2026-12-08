using WashLabs.Models.DTOs;

namespace WashLabs.Services.Interfaces;

public interface IFacturaService
{
    Task<IReadOnlyList<MetodoCobroDTO>> MetodosCobroAsync(CancellationToken ct);
    Task<ResultadoCobroDTO> CobrarAsync(long id, int usuarioId, byte metodoId, decimal? recibido, CancellationToken ct);
    Task<long?> EmitirAsync(EmitirFacturaDTO solicitud, int usuarioId, TipoCambioVentaDTO? tasa, CancellationToken ct);
    Task<long?> ReservarPremioProformaAsync(int clienteId, int vehiculoId, int productoId, CancellationToken ct);
    Task<bool> AgregarProductoAsync(long id, int productoId, decimal cantidad, int usuarioId, CancellationToken ct, decimal? precioUnitario = null, string? observaciones = null);
    Task<bool> AgregarServicioAsync(long id, int servicioId, decimal cantidad, int usuarioId, CancellationToken ct, string? observaciones = null);
    Task<bool> CambiarCantidadAsync(long id, long detalleId, decimal cantidad, int usuarioId, CancellationToken ct);
    Task<bool> QuitarProductoAsync(long id, long detalleId, int usuarioId, CancellationToken ct);
    Task<HistorialFacturacionDTO> ConsultarAsync(FiltroFacturacionDTO filtro, int usuarioId, CancellationToken ct);
    Task<HistorialFacturacionDTO> OpcionesAsync(int usuarioId, CancellationToken ct);
    Task<IReadOnlyList<FacturaResumenDTO>> ListarAsync(CancellationToken cancellationToken, int usuarioId);
    Task<FacturaDTO?> ObtenerAsync(long id, CancellationToken cancellationToken, int usuarioId);
}
