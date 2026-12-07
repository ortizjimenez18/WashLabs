using System.ComponentModel.DataAnnotations;
using WashLabs.Data.Interfaces;
using WashLabs.Models.DTOs;
using WashLabs.Models.ViewModels;
using WashLabs.Services.Interfaces;
using WashLabs.Services.Mappers;

namespace WashLabs.Services.Implementations;

public sealed class AgendaAdministracionService(IAgendaAdministracionRepository repo) : IAgendaAdministracionService
{
    public static DateOnly Hoy => DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTimeOffset.UtcNow,"Central America Standard Time").DateTime);
    public async Task<IReadOnlyList<AgendaSucursalDTO>> SucursalesPermitidasAsync(int usuarioId, CancellationToken ct) =>
        (await repo.SucursalesPermitidasAsync(usuarioId, ct)).Select(AgendaAdministracionMapper.ToDTO).ToArray();

    public async Task<AgendaSemanal> SemanaAsync(int sucursalId, DateOnly lunes, IReadOnlyList<AgendaSucursalDTO> sucursales, CancellationToken ct)
    {
        var domingo = lunes.AddDays(6);
        var horarios = (await repo.HorariosAsync(sucursalId, ct)).Where(h => h.Activo && h.FechaVigenciaDesde <= domingo
            && (!h.FechaVigenciaHasta.HasValue || h.FechaVigenciaHasta >= lunes)).Select(AgendaAdministracionMapper.ToDTO).ToArray();
        var bloqueos = (await repo.BloqueosAsync(sucursalId, ct)).Where(b => b.Fecha >= lunes && b.Fecha <= domingo)
            .Select(AgendaAdministracionMapper.ToDTO).ToArray();
        var citas = (await repo.CitasAsync(sucursalId, lunes, domingo, ct)).Select(c => new CitaAgendaDTO(
            c.CitaId, c.Fecha, c.HoraInicio, c.HoraFin, NombreCatalogo.ParaMostrar(c.Servicio.Nombre),
            ReservaMapper.ToDTO(c.EstadoCita), c.ServicioId)).ToArray();
        return new(sucursalId, lunes, sucursales, horarios, bloqueos, citas);
    }
    public async Task<AgendaListado> ListarAsync(int? id,CancellationToken ct=default)
    {
        var sucursales=(await repo.SucursalesAsync(ct)).Select(AgendaAdministracionMapper.ToDTO).ToList();
        return new() { SucursalId=id,Sucursales=sucursales,
            Horarios=id.HasValue ? (await repo.HorariosAsync(id.Value,ct)).Select(AgendaAdministracionMapper.ToDTO).ToList() : [],
            Bloqueos=id.HasValue ? (await repo.BloqueosAsync(id.Value,ct)).Select(AgendaAdministracionMapper.ToDTO).ToList() : [] };
    }
    public async Task CargarSucursalesAsync(AgendaFormulario f,CancellationToken ct=default)=>f.Sucursales=(await repo.SucursalesAsync(ct)).Where(s=>s.Activa).Select(AgendaAdministracionMapper.ToDTO).ToList();
    public async Task<HorarioAdministracionDTO?> HorarioAsync(int id,CancellationToken ct=default)=>await repo.HorarioAsync(id,ct) is {} h ? AgendaAdministracionMapper.ToDTO(h) : null;
    public async Task<BloqueoAdministracionDTO?> BloqueoAsync(long id,CancellationToken ct=default)=>await repo.BloqueoAsync(id,ct) is {} b ? AgendaAdministracionMapper.ToDTO(b) : null;
    public async Task<ResultadoAgendaDTO> GuardarAsync(AgendaFormulario f,int actor,CancellationToken ct=default)
    {
        var errores=new List<ValidationResult>();
        if(!Validator.TryValidateObject(f,new ValidationContext(f),errores,true)) return new(null,string.Join(" ",errores.Select(e=>e.ErrorMessage)));
        if(f.Fecha!.Value<Hoy) return new(null,"La fecha debe ser igual o posterior a la fecha actual de Costa Rica.");
        if (f.RepetirHasta is { } hasta && (f.EsBloqueo || hasta < f.Fecha.Value || hasta.DayNumber - f.Fecha.Value.DayNumber > 366))
            return new(null, "El rango de repetición debe terminar a partir de la fecha inicial y abarcar como máximo 366 días.");
        if(f.HoraInicio>=f.HoraFin) return new(null,"La hora inicial debe ser menor que la hora final.");
        if(f.HoraInicio!.Value.Ticks%TimeSpan.TicksPerMinute!=0 || f.HoraFin!.Value.Ticks%TimeSpan.TicksPerMinute!=0) return new(null,"Ingrese horas con precisión de minutos, sin segundos.");
        if(f.EsBloqueo && string.IsNullOrWhiteSpace(f.Motivo)) return new(null,"El motivo del bloqueo es obligatorio.");
        return await repo.GuardarAsync(f,actor,context=>ValidarConflictos(f,context),ct);
    }
    public static string? ValidarConflictos(AgendaFormulario f,ContextoAgendaDTO c)
    {
        if(f.Fecha<Hoy) return "La fecha debe ser igual o posterior a la fecha actual de Costa Rica.";
        if(!c.SucursalActiva) return "La sucursal no existe o está inactiva.";
        if(!c.ActorAutorizado) return "La sesión no tiene permiso para modificar la agenda de esta sucursal.";
        bool Cruza(IntervaloAgendaDTO i)=>f.HoraInicio!.Value<i.Fin && i.Inicio<f.HoraFin!.Value;
        if(c.Horarios.Any(Cruza)) return f.EsBloqueo ? "El bloqueo seleccionado se superpone con un horario registrado para esta sucursal." : "El horario seleccionado se superpone con otro horario registrado para esta sucursal.";
        if(c.Bloqueos.Any(Cruza)) return f.EsBloqueo ? "El bloqueo seleccionado se superpone con otro bloqueo registrado para esta sucursal." : "El horario seleccionado se superpone con un bloqueo registrado para esta sucursal.";
        if(f.EsBloqueo && c.Citas.Any(Cruza)) return "El bloqueo se sobrepone con una cita existente de la sucursal.";
        return null;
    }
}
