using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;
using WashLabs.Models.DTOs;
using WashLabs.Services.Interfaces;
using WashLabs.ViewModels;
namespace WashLabs.Controllers;

public sealed class CuentaController(ICuentaService cuentas, IActionDescriptorCollectionProvider acciones) : Controller
{
    private IActionResult InicioPerfil(string? rol) => rol is "Administrador" or "Encargado"
        ? RedirectToAction("Index", "Dashboard") : RedirectToAction("Index", "Home");

    private bool DestinoPermitido(string? retorno, string rol)
    {
        if (!Url.IsLocalUrl(retorno)) return false;
        var ruta = retorno!.Split('?', '#')[0].TrimStart('~');
        if (!new PathString(ruta).StartsWithSegments(Request.PathBase, out var relativa)) return false;
        var segmentos = relativa.Value?.Split('/', StringSplitOptions.RemoveEmptyEntries) ?? [];
        if (segmentos.Length > 3 || segmentos.Any(s => s is "." or "..")) return false;
        var controlador = segmentos.ElementAtOrDefault(0) ?? "Home";
        var accion = segmentos.ElementAtOrDefault(1) ?? "Index";
        return acciones.ActionDescriptors.Items.OfType<ControllerActionDescriptor>().Any(a =>
            a.AttributeRouteInfo is null && a.ControllerName.Equals(controlador, StringComparison.OrdinalIgnoreCase) &&
            a.ActionName.Equals(accion, StringComparison.OrdinalIgnoreCase) &&
            a.ActionConstraints?.OfType<HttpMethodActionConstraint>().All(c => c.HttpMethods.Contains("GET")) != false &&
            (a.EndpointMetadata.OfType<IAllowAnonymous>().Any() || a.EndpointMetadata.OfType<IAuthorizeData>().All(regla =>
                string.IsNullOrEmpty(regla.Policy) && (string.IsNullOrEmpty(regla.Roles) ||
                    regla.Roles.Split(',').Any(r => r.Trim() == rol)))));
    }

    private async Task AbrirSesion(UsuarioSesionDTO usuario, bool recordar)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, usuario.UsuarioId.ToString()),
            new Claim(ClaimTypes.Name, usuario.Nombre), new Claim(ClaimTypes.Email, usuario.Correo),
            new Claim(ClaimTypes.Role, usuario.Rol), new Claim("SucursalId", usuario.SucursalId?.ToString() ?? ""),
            new Claim("VersionAcceso", usuario.VersionAcceso) };
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)),
            new AuthenticationProperties { IsPersistent = recordar });
    }
    [AllowAnonymous, HttpGet]
    public IActionResult Entrar(string? returnUrl = null) => User.Identity?.IsAuthenticated == true
        ? InicioPerfil(User.FindFirstValue(ClaimTypes.Role)) : View(new EntrarViewModel { ReturnUrl = Url.IsLocalUrl(returnUrl) ? returnUrl : null });

    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken, EnableRateLimiting("acceso")]
    public async Task<IActionResult> Entrar(EntrarViewModel model, CancellationToken ct)
    {
        if (ModelState.IsValid)
        {
            var usuario = await cuentas.IniciarAsync(model.Correo, model.Clave, ct);
            if (usuario is not null)
            {
                await AbrirSesion(usuario, model.Recordarme);
                return DestinoPermitido(model.ReturnUrl, usuario.Rol) ? LocalRedirect(model.ReturnUrl!) : InicioPerfil(usuario.Rol);
            }
            ModelState.AddModelError("", "El correo o la contraseña no son correctos.");
        }
        model.Clave = "";
        ModelState.SetModelValue(nameof(model.Clave), "", "");
        return View(model);
    }
    [AllowAnonymous, HttpGet]
    public IActionResult Registrarse() => View(new RegistroCuentaDTO());

    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken, EnableRateLimiting("acceso")]
    public async Task<IActionResult> Registrarse(RegistroCuentaDTO model, CancellationToken ct)
    {
        if (ModelState.IsValid)
        {
            var resultado = await cuentas.RegistrarAsync(model, ct);
            if (resultado.Exito)
            {
                var usuario = await cuentas.IniciarAsync(model.Correo, model.Clave, ct);
                if (usuario is not null) await AbrirSesion(usuario, false);
                TempData["Exito"] = "Cuenta creada correctamente.";
                return RedirectToAction("Index", "Home");
            }
            ModelState.AddModelError("", resultado.Error ?? "No se pudo crear la cuenta.");
        }
        model.Clave = model.ConfirmarClave = "";
        ModelState.SetModelValue(nameof(model.Clave), "", ""); ModelState.SetModelValue(nameof(model.ConfirmarClave), "", "");
        return View(model);
    }
    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Salir()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }
    [AllowAnonymous]
    public IActionResult SinPermiso() { Response.StatusCode = 403; return View(); }
}
