using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WashLabs.Data.Context;
using WashLabs.Data.Entities;
using WashLabs.Data.Interfaces;
using WashLabs.Models.DTOs;
using WashLabs.Models.ViewModels;

namespace WashLabs.Data.Repositories;

public sealed class AgendaAdministracionRepository(WashLabsDbContext db) : IAgendaAdministracionRepository
{
    public async Task<IReadOnlyList<Sucursal>> SucursalesAsync(CancellationToken ct) => await db.Sucursales.AsNoTracking().OrderBy(s=>s.Nombre).ToListAsync(ct);
    private IQueryable<Sucursal> SucursalesPermitidas(int usuarioId) => db.Sucursales.AsNoTracking().Where(s =>
        db.Usuarios.Any(u => u.UsuarioId == usuarioId && u.Activo && (u.Rol.Nombre == "Administrador" ||
            u.Rol.Nombre == "Encargado" && s.Activa && u.SucursalId == s.SucursalId)));

    public async Task<IReadOnlyList<Sucursal>> SucursalesPermitidasAsync(int usuarioId, CancellationToken ct) =>
        await SucursalesPermitidas(usuarioId).OrderBy(s => s.Nombre).ToListAsync(ct);

    public async Task<IReadOnlyList<Cita>> CitasAsync(int sucursalId, DateOnly desde, DateOnly hasta, CancellationToken ct) =>
        await db.Citas.AsNoTracking().Where(c => c.SucursalId == sucursalId && c.Fecha >= desde && c.Fecha <= hasta)
            .Include(c => c.Servicio).Include(c => c.EstadoCita).OrderBy(c => c.Fecha).ThenBy(c => c.HoraInicio).ToListAsync(ct);
    public async Task<IReadOnlyList<HorarioSucursal>> HorariosAsync(int id, CancellationToken ct) => await db.HorariosSucursal.AsNoTracking().Include(h=>h.Sucursal).Where(h=>h.SucursalId==id).OrderBy(h=>h.FechaVigenciaDesde).ThenBy(h=>h.DiaSemana).ThenBy(h=>h.HoraInicio).ToListAsync(ct);
    public async Task<IReadOnlyList<BloqueoAgenda>> BloqueosAsync(int id, CancellationToken ct) => await db.BloqueosAgenda.AsNoTracking().Include(b=>b.Sucursal).Include(b=>b.CreadoPorUsuario).Where(b=>b.SucursalId==id).OrderBy(b=>b.Fecha).ThenBy(b=>b.HoraInicio).ToListAsync(ct);
    public Task<HorarioSucursal?> HorarioAsync(int id, CancellationToken ct) => db.HorariosSucursal.AsNoTracking().Include(h=>h.Sucursal).SingleOrDefaultAsync(h=>h.HorarioSucursalId==id,ct);
    public Task<BloqueoAgenda?> BloqueoAsync(long id, CancellationToken ct) => db.BloqueosAgenda.AsNoTracking().Include(b=>b.Sucursal).Include(b=>b.CreadoPorUsuario).SingleOrDefaultAsync(b=>b.BloqueoAgendaId==id,ct);
    public async Task<ResultadoAgendaDTO> GuardarAsync(AgendaFormulario f, int actor, Func<ContextoAgendaDTO,string?> validar, CancellationToken ct)
    {
        try { return await GuardarTransaccionAsync(f, actor, validar, ct); }
        catch (SqlException ex) when (ex.Number is 1205 or 1222 or 51000)
        { return new(null, "La agenda está siendo actualizada. Intente guardar de nuevo."); }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sql && sql.Number is 1205 or 1222)
        { return new(null, "La agenda está siendo actualizada. Intente guardar de nuevo."); }
    }
    private async Task<ResultadoAgendaDTO> GuardarTransaccionAsync(AgendaFormulario f, int actor, Func<ContextoAgendaDTO,string?> validar, CancellationToken ct)
    {
        await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.Serializable,ct);
        var recurso="WashLabs:Agenda:Sucursal:"+f.SucursalId;
        await db.Database.ExecuteSqlInterpolatedAsync($"DECLARE @r int; EXEC @r=sys.sp_getapplock @Resource={recurso}, @LockMode='Exclusive', @LockOwner='Transaction', @LockTimeout=15000; IF @r < 0 THROW 51000, 'No se pudo bloquear la agenda.', 1;",ct);
        var desde = f.Fecha!.Value;
        var cantidad = f.RepetirHasta is { } hasta ? (hasta.DayNumber - desde.DayNumber) / 7 + 1 : 1;
        var fechas = Enumerable.Range(0, cantidad).Select(semana => desde.AddDays(semana * 7)).ToArray();
        var sucursalActiva = await db.Sucursales.AnyAsync(s => s.SucursalId == f.SucursalId && s.Activa, ct);
        var autorizado = await SucursalesPermitidas(actor).AnyAsync(s => s.SucursalId == f.SucursalId, ct);
        var conflictos = new List<ConflictoAgendaDTO>();
        foreach (var fecha in fechas)
        {
            var contexto = await ContextoAsync(f.SucursalId, fecha, sucursalActiva, autorizado, ct);
            var error = validar(contexto);
            if (error is not null) conflictos.Add(new(fecha, error));
        }
        if (conflictos.Count > 0)
            return f.RepetirHasta.HasValue ? new(null, conflictos[0].Mensaje, conflictos) : new(null, conflictos[0].Mensaje);

        long id;
        if (f.EsBloqueo)
        {
            var bloqueo = new BloqueoAgenda { SucursalId = f.SucursalId, Fecha = desde, HoraInicio = f.HoraInicio,
                HoraFin = f.HoraFin, DiaCompleto = false, Motivo = f.Motivo!.Trim(), CreadoPorUsuarioId = actor };
            db.BloqueosAgenda.Add(bloqueo);
            await db.SaveChangesAsync(ct);
            id = bloqueo.BloqueoAgendaId;
        }
        else
        {
            var horarios = fechas.Select(fecha => new HorarioSucursal { SucursalId = f.SucursalId,
                DiaSemana = (byte)(((int)fecha.DayOfWeek + 6) % 7 + 1), FechaVigenciaDesde = fecha, FechaVigenciaHasta = fecha,
                HoraInicio = f.HoraInicio!.Value, HoraFin = f.HoraFin!.Value, Activo = true }).ToArray();
            db.HorariosSucursal.AddRange(horarios);
            await db.SaveChangesAsync(ct);
            id = horarios[0].HorarioSucursalId;
        }
        await tx.CommitAsync(ct);
        return new(id, null);
    }

    private async Task<ContextoAgendaDTO> ContextoAsync(int sucursalId, DateOnly fecha, bool activa, bool autorizado, CancellationToken ct)
    {
        var dia=(byte)(((int)fecha.DayOfWeek+6)%7+1);
        var horarios=await db.HorariosSucursal.AsNoTracking().Where(h=>h.SucursalId==sucursalId && h.Activo && h.DiaSemana==dia && h.FechaVigenciaDesde<=fecha && (h.FechaVigenciaHasta==null || h.FechaVigenciaHasta>=fecha)).Select(h=>new IntervaloAgendaDTO(h.HoraInicio,h.HoraFin)).ToListAsync(ct);
        var bloqueos=await db.BloqueosAgenda.AsNoTracking().Where(b=>b.SucursalId==sucursalId && b.Fecha==fecha).Select(b=>new IntervaloAgendaDTO(b.DiaCompleto ? TimeOnly.MinValue : b.HoraInicio!.Value,b.DiaCompleto ? TimeOnly.MaxValue : b.HoraFin!.Value)).ToListAsync(ct);
        var citas=await db.Citas.AsNoTracking().Where(c=>c.SucursalId==sucursalId && c.Fecha==fecha && c.EstadoCita.Nombre!="Cancelada" && c.EstadoCita.Nombre!="No asistió").Select(c=>new IntervaloAgendaDTO(c.HoraInicio,c.HoraFin)).ToListAsync(ct);
        return new(activa, autorizado, horarios, bloqueos, citas);
    }
}
