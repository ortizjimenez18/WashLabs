using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WashLabs.Models;
using WashLabs.Models.DTOs;
using WashLabs.Models.ViewModels;
using WashLabs.Services.Interfaces;

namespace WashLabs.Controllers;

[Authorize(Roles = "Administrador")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class UsuariosController(IUsuarioService service, ICuentaService cuentas) : Controller
{
    [HttpGet]
    public IActionResult CrearEncargado() => FormularioEncargado(new());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearEncargado(RegistroCuentaDTO cuenta, CancellationToken ct)
    {
        if (ModelState.IsValid)
        {
            var resultado = await cuentas.RegistrarEncargadoAsync(cuenta, User.Id(), ct);
            if (resultado.Exito)
            {
                TempData["Exito"] = "Encargado registrado. Asignale una sucursal desde Mantenimiento de sucursales.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", resultado.Error ?? "No se pudo registrar el encargado.");
        }
        return FormularioEncargado(cuenta);
    }

    private IActionResult FormularioEncargado(RegistroCuentaDTO cuenta)
    {
        ViewData["CrearEncargado"] = true;
        return View("~/Views/Cuenta/Registrarse.cshtml", cuenta);
    }
    public async Task<IActionResult> Index(CancellationToken ct, string? busqueda = null)
    {
        var usuarios = await service.ListarAsync(ct);
        var termino = busqueda?.Trim();
        ViewData["Busqueda"] = termino;
        return View(string.IsNullOrEmpty(termino) ? usuarios : usuarios.Where(u =>
            u.NombreCompleto.Contains(termino, StringComparison.CurrentCultureIgnoreCase) ||
            u.Correo.Contains(termino, StringComparison.OrdinalIgnoreCase)).ToArray());
    }

    public async Task<IActionResult> Detalle(int id, CancellationToken ct)
    {
        var usuario = await service.ObtenerAsync(id, ct);
        return usuario is null ? NotFound() : View(usuario);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, EditarUsuarioDTO datos, CancellationToken ct)
    {
        var usuario = await service.ObtenerAsync(id, ct);
        if (usuario is null || !usuario.Activo || usuario.Rol is not ("Cliente" or "Encargado")) return NotFound();
        if (ModelState.IsValid && await service.EditarAsync(id, datos, User.Id(), ct))
        {
            TempData["Exito"] = "Datos del usuario actualizados.";
            return RedirectToAction(nameof(Detalle), new { id });
        }
        if (ModelState.IsValid) ModelState.AddModelError("", "No se pudieron actualizar los datos del usuario.");
        ViewData["Edicion"] = datos;
        return View(nameof(Detalle), usuario);
    }

    [HttpGet]
    public async Task<IActionResult> CambiarRol(int id, CancellationToken ct) =>
        await service.FormularioRolAsync(id, ct) is { } f ? View(f) : NotFound();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarRol(int id, CambiarRolFormulario formulario, CancellationToken ct)
    {
        if (id != formulario.UsuarioId) return BadRequest();
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var administradorId)) return Forbid();
        if (ModelState.IsValid)
        {
            var error = await service.CambiarRolAsync(formulario, administradorId, ct);
            if (error is null)
            {
                TempData["Exito"] = "Rol actualizado correctamente. El usuario deberá iniciar sesión nuevamente.";
                return RedirectToAction(nameof(Detalle), new { id });
            }
            ModelState.AddModelError("", error);
        }
        await service.CargarFormularioRolAsync(formulario, ct);
        if (formulario.Usuario is null) return NotFound();
        return View(formulario);
    }
}
