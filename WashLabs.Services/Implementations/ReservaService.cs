using WashLabs.Data.Interfaces;
using WashLabs.Models.DTOs;
using WashLabs.Services.Interfaces;
using WashLabs.Services.Mappers;
using System.ComponentModel.DataAnnotations;

namespace WashLabs.Services.Implementations;

public sealed class ReservaService(IReservaRepository repository) : IReservaService
{
    public Task<bool> IniciarAtencionAsync(long id, int usuarioId, CancellationToken ct) =>
        repository.IniciarAtencionAsync(id, usuarioId, DisponibilidadReserva.Ahora, ct);
    public Task<bool> ConfirmarAsync(long id, int clienteId, CancellationToken ct) =>
        repository.ConfirmarAsync(id, clienteId, DisponibilidadReserva.Ahora, ct);
    public Task<bool> ReprogramarAsync(long id, int usuarioId, DateOnly fecha, TimeOnly hora, CancellationToken ct, int? servicioId = null) =>
        repository.ReprogramarAsync(id, usuarioId, fecha, hora, ct, servicioId);
    public async Task<ReservasHistorialDTO> ListarClienteAsync(int clienteId, CancellationToken ct = default) =>
        new("", "", (await repository.ListarClienteAsync(clienteId, ct)).Select(ReservaMapper.ToResumenDTO).ToArray(), true);
    public async Task<ReservaDTO?> ObtenerClienteAsync(long id, int clienteId, CancellationToken ct = default)
    {
        var cita = await repository.ObtenerClienteAsync(id, clienteId, ct);
        return cita is null ? null : ReservaMapper.ToDTO(cita);
    }
    public Task<FormularioReservaDTO?> FormularioAsync(int encargadoId, CancellationToken ct = default, int? sucursalId = null) => repository.FormularioAsync(encargadoId, ct, sucursalId);

    public async Task<IReadOnlyList<TimeOnly>> HorariosAsync(int encargadoId, int servicioId, DateOnly fecha, CancellationToken ct = default, int? sucursalId = null) =>
        DisponibilidadReserva.Calcular(await repository.AgendaAsync(encargadoId, servicioId, fecha, ct, sucursalId), fecha);

    public async Task<ResultadoCrearReservaDTO> CrearAsync(CrearReservaDTO solicitud, int encargadoId, CancellationToken ct = default, int? creadorId = null)
    {
        var errores = new List<ValidationResult>();
        if (!Validator.TryValidateObject(solicitud, new ValidationContext(solicitud), errores, true))
            return new(false, null, errores[0].ErrorMessage);
        foreach (var respuesta in solicitud.Respuestas)
            if (!Validator.TryValidateObject(respuesta, new ValidationContext(respuesta), errores, true))
                return new(false, null, errores[^1].ErrorMessage);
        return await repository.CrearAsync(solicitud, encargadoId, creadorId ?? encargadoId, ct);
    }
    public async Task<ReservasHistorialDTO?> ListarAsync(int encargadoId, CancellationToken cancellationToken = default, string? cliente = null, DateOnly? fecha = null, string? estado = null, string? tipoLavado = null, int? servicioId = null)
    {
        var encargado = await repository.ObtenerEncargadoAsync(encargadoId, cancellationToken);
        if (encargado is null) return null;
        var reservas = await repository.ListarAsync(encargadoId, cancellationToken, cliente?.Trim(), fecha, estado?.Trim(), tipoLavado?.Trim(), servicioId);
        return new(encargado.NombreCompleto, encargado.Sucursal?.Nombre ?? "Todas las sucursales",
            reservas.Select(ReservaMapper.ToResumenDTO).ToArray(), ClienteFiltro: cliente, FechaFiltro: fecha);
    }

    public async Task<ReservaDTO?> ObtenerAsync(long id, int encargadoId, CancellationToken cancellationToken = default)
    {
        if (id <= 0 || encargadoId <= 0) return null;
        var reserva = await repository.ObtenerAsync(id, encargadoId, cancellationToken);
        return reserva is null ? null : ReservaMapper.ToDTO(reserva);
    }
}
