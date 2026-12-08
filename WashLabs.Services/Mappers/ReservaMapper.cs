using System.Text.RegularExpressions;
using WashLabs.Data.Entities;
using WashLabs.Models.DTOs;

namespace WashLabs.Services.Mappers;

public static partial class ReservaMapper
{
    [GeneratedRegex("^#[0-9a-fA-F]{6}$", RegexOptions.CultureInvariant)]
    private static partial Regex ColorHexValido();

    public static EstadoReservaDTO ToDTO(EstadoCita estado)
    {
        var color = estado.ColorHex.Trim();
        return new(estado.Nombre, ColorHexValido().IsMatch(color) ? color : "#73787D");
    }

    public static ReservaResumenDTO ToResumenDTO(Cita cita) => new(cita.CitaId, cita.Fecha,
        cita.HoraInicio, cita.Cliente.NombreCompleto, NombreCatalogo.ParaMostrar(cita.Servicio.Nombre), ToDTO(cita.EstadoCita), cita.ServicioId);

    public static ReservaDTO ToDTO(Cita cita) => new(cita.CitaId, cita.FechaCreacion, cita.Fecha,
        cita.HoraInicio, cita.HoraFin, cita.Sucursal.Nombre, NombreCatalogo.ParaMostrar(cita.Servicio.Nombre), ToDTO(cita.EstadoCita),
        cita.RespuestasReserva.OrderBy(r => r.PreguntaReserva.Orden).ThenBy(r => r.PreguntaReservaId)
            .Select(r => new RespuestaReservaDTO(r.PreguntaReserva.Pregunta, r.Respuesta, r.PreguntaReservaId)).ToArray(),
        cita.Vehiculo.Matricula, cita.ClienteId, cita.Facturas?.FacturaId,
        cita.Cliente?.NombreCompleto, cita.Cliente?.Correo, cita.Observaciones,
        cita.Facturas?.Observaciones == CanjeWashPoints.Concepto)
        { Responsable = cita.CreadoPorUsuario?.NombreCompleto,
            EncargadoAtencion = cita.HistorialEstadoCita.Where(h => h.EstadoNuevo?.Nombre == "En proceso")
                .OrderByDescending(h => h.FechaCambio).ThenByDescending(h => h.HistorialEstadoCitaId)
                .Select(h => h.Usuario?.NombreCompleto).FirstOrDefault(),
            TipoLavado = cita.Servicio.TipoLavado, ServicioId = cita.ServicioId };
}
