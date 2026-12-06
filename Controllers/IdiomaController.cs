using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using WashLabs.Localization;

namespace WashLabs.Controllers;

public sealed class IdiomaController : Controller
{
    // El selector envía el cambio por POST; MVC valida el token antifalsificación del formulario.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Cambiar(string? idioma, string? retorno)
    {
        // Acepta únicamente idiomas registrados y una dirección de retorno dentro del sitio.
        var seleccionado = Idiomas.Disponibles.FirstOrDefault(opcion => opcion.Codigo == idioma);
        if (seleccionado.Codigo is null || !Url.IsLocalUrl(retorno))
        {
            return BadRequest();
        }

        // Guarda la preferencia en .AspNetCore.Culture con el formato c=es-CR|uic=<idioma>.
        // La cultura de trabajo se conserva; la cultura de interfaz cambia las traducciones.
        Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(Idiomas.Predeterminado, seleccionado.Codigo)),
            // La cookie dura un año, se limita a la aplicación y no es accesible desde JavaScript.
            // Secure exige HTTPS cuando la solicitud actual también utiliza HTTPS.
            new CookieOptions
            {
                Path = Request.PathBase.HasValue ? Request.PathBase.Value : "/",
                HttpOnly = true,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                MaxAge = TimeSpan.FromDays(365),
                IsEssential = true
            });

        // Vuelve a la pantalla y sus filtros; la siguiente solicitud aplica el idioma guardado.
        return LocalRedirect(retorno!);
    }
}
