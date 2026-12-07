using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Globalization;
using WashLabs.Localization;
using WashLabs.Models;
using WashLabs.Models.ViewModels;
using WashLabs.Services.Implementations;
using WashLabs.Services.Interfaces;

namespace WashLabs.Controllers;

[Authorize(Roles = "Administrador,Encargado")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class HorariosController(IAgendaAdministracionService service, IStringLocalizer<Textos> textos) : Controller
{
    public async Task<IActionResult> Index(int? sucursalId, CancellationToken ct)
    {
        var sucursales = await service.SucursalesPermitidasAsync(User.Id(), ct);
        sucursalId ??= User.IsInRole("Encargado") ? sucursales.FirstOrDefault()?.SucursalId : null;
        if (sucursalId.HasValue && !sucursales.Any(s => s.SucursalId == sucursalId)) return NotFound();
        var modelo = await service.ListarAsync(sucursalId, ct);
        modelo.Sucursales = sucursales;
        return View(modelo);
    }

    public async Task<IActionResult> Semana(int? sucursalId, DateOnly? fecha, CancellationToken ct)
    {
        if (!ModelState.IsValid) return BadRequest();
        var sucursales = await service.SucursalesPermitidasAsync(User.Id(), ct);
        sucursalId ??= sucursales.FirstOrDefault()?.SucursalId;
        if (sucursalId is not { } id || !sucursales.Any(s => s.SucursalId == id)) return NotFound();
        var dia = fecha ?? AgendaAdministracionService.Hoy;
        if (dia.DayNumber < 14 || dia.DayNumber > DateOnly.MaxValue.DayNumber - 14) return BadRequest();
        var lunes = dia.AddDays(-((int)dia.DayOfWeek + 6) % 7);
        return View(await service.SemanaAsync(id, lunes, sucursales, ct));
    }

    [HttpGet]
    public Task<IActionResult> CrearHorario(int? sucursalId, CancellationToken ct) => Formulario(sucursalId, false, ct);

    [HttpGet]
    public Task<IActionResult> CrearBloqueo(int? sucursalId, CancellationToken ct) => Formulario(sucursalId, true, ct);

    private async Task<IActionResult> Formulario(int? id, bool bloqueo, CancellationToken ct)
    {
        var sucursales = (await service.SucursalesPermitidasAsync(User.Id(), ct)).Where(s => s.Activa).ToArray();
        if (id.HasValue && !sucursales.Any(s => s.SucursalId == id)) return NotFound();
        var f = new AgendaFormulario { SucursalId = id ?? (User.IsInRole("Encargado") ? sucursales.FirstOrDefault()?.SucursalId ?? 0 : 0),
            EsBloqueo = bloqueo, Sucursales = sucursales };
        return View("Formulario", f);
    }

    public async Task<IActionResult> DetalleHorario(int id, CancellationToken ct) =>
        await service.HorarioAsync(id, ct) is { } horario && await PuedeConsultar(horario.SucursalId, ct) ? View(horario) : NotFound();

    public async Task<IActionResult> DetalleBloqueo(long id, CancellationToken ct) =>
        await service.BloqueoAsync(id, ct) is { } bloqueo && await PuedeConsultar(bloqueo.SucursalId, ct) ? View(bloqueo) : NotFound();

    private async Task<bool> PuedeConsultar(int id, CancellationToken ct) =>
        (await service.SucursalesPermitidasAsync(User.Id(), ct)).Any(s => s.SucursalId == id);

    [HttpGet]
    public async Task<IActionResult> Repetir(int id, CancellationToken ct)
    {
        if (await service.HorarioAsync(id, ct) is not { Activo: true } horario || !await PuedeConsultar(horario.SucursalId, ct))
            return NotFound();
        return View("Formulario", new AgendaFormulario { HorarioOrigenId = id, SucursalId = horario.SucursalId,
            HoraInicio = horario.Inicio, HoraFin = horario.Fin, Sucursales = [new(horario.SucursalId, horario.Sucursal, true)] });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Repetir(int id, DateOnly? fecha, DateOnly? repetirHasta, CancellationToken ct)
    {
        if (await service.HorarioAsync(id, ct) is not { Activo: true } horario || !await PuedeConsultar(horario.SucursalId, ct))
            return NotFound();
        if (fecha is null || repetirHasta is null || fecha > repetirHasta)
            ModelState.AddModelError("", "Indica un rango de fechas válido.");
        return await Guardar(new AgendaFormulario { HorarioOrigenId = id, SucursalId = horario.SucursalId, Fecha = fecha,
            RepetirHasta = repetirHasta, HoraInicio = horario.Inicio, HoraFin = horario.Fin }, false, ct);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> CrearHorario(AgendaFormulario f, CancellationToken ct) => GuardarNuevo(f, false, ct);

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> CrearBloqueo(AgendaFormulario f, CancellationToken ct) => GuardarNuevo(f, true, ct);

    private Task<IActionResult> GuardarNuevo(AgendaFormulario f, bool bloqueo, CancellationToken ct)
    {
        f.HorarioOrigenId = null;
        f.RepetirHasta = null;
        return Guardar(f, bloqueo, ct);
    }

    private async Task<IActionResult> Guardar(AgendaFormulario f, bool bloqueo, CancellationToken ct)
    {
        f.EsBloqueo = bloqueo;
        f.Sucursales = (await service.SucursalesPermitidasAsync(User.Id(), ct)).Where(s => s.Activa &&
            (!f.HorarioOrigenId.HasValue || s.SucursalId == f.SucursalId)).ToArray();
        if (f.SucursalId > 0 && !f.Sucursales.Any(s => s.SucursalId == f.SucursalId)) return NotFound();
        if (ModelState.IsValid)
        {
            var resultado = await service.GuardarAsync(f, User.Id(), ct);
            if (resultado.Error is null)
            {
                TempData["Exito"] = bloqueo ? "Bloqueo guardado correctamente." :
                    f.HorarioOrigenId.HasValue ? "Horarios repetidos correctamente." : "Horario guardado correctamente.";
                return RedirectToAction(bloqueo ? nameof(DetalleBloqueo) : nameof(DetalleHorario), new { id = resultado.Id });
            }
            if (resultado.Conflictos is { Count: > 0 } conflictos)
            {
                foreach (var conflicto in conflictos)
                    ModelState.AddModelError("", textos["{0}: {1}", conflicto.Fecha.ToString("d", CultureInfo.CurrentUICulture),
                        textos[conflicto.Mensaje].Value].Value);
            }
            else ModelState.AddModelError("", resultado.Error);
        }
        return View("Formulario", f);
    }
}
