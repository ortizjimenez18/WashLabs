namespace WashLabs.Models.DTOs;

public sealed record EstadoReservaDTO(string Nombre, string ColorHex);
public sealed record ReservaResumenDTO(long CitaId, DateOnly Fecha, TimeOnly HoraInicio,
    string Cliente, string Servicio, EstadoReservaDTO Estado, int ServicioId = 0);
public sealed record ReservasHistorialDTO(string Encargado, string Sucursal,
    IReadOnlyList<ReservaResumenDTO> Reservas, bool EsCliente = false, string? ClienteFiltro = null, DateOnly? FechaFiltro = null);
public sealed record RespuestaReservaDTO(string Pregunta, string Respuesta, int PreguntaId = 0);
public sealed record ReservaDTO(long CitaId, DateTime FechaCreacion, DateOnly Fecha,
    TimeOnly HoraInicio, TimeOnly HoraFin, string Sucursal, string Servicio,
    EstadoReservaDTO Estado, IReadOnlyList<RespuestaReservaDTO> Respuestas, string Matricula, int ClienteId, long? FacturaId = null,
    string? Cliente = null, string? CorreoCliente = null, string? Observaciones = null, bool TieneCanjeWashPoints = false)
{
    public string? Responsable { get; init; }
    public string? EncargadoAtencion { get; init; }
    public string Modalidad => "Atención en sucursal";
    public string? TipoLavado { get; init; }
    public int ServicioId { get; init; }
}
