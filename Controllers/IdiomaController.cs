using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using WashLabs.Localization;

namespace WashLabs.Controllers;

public sealed class IdiomaController : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Cambiar(string? idioma, string? retorno)
    {
        var seleccionado = Idiomas.Disponibles.FirstOrDefault(opcion => opcion.Codigo == idioma);
        if (seleccionado.Codigo is null || !Url.IsLocalUrl(retorno))
        {
            return BadRequest();
        }

        Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(Idiomas.Predeterminado, seleccionado.Codigo)),
            new CookieOptions
            {
                Path = Request.PathBase.HasValue ? Request.PathBase.Value : "/",
                HttpOnly = true,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                MaxAge = TimeSpan.FromDays(365),
                IsEssential = true
            });

        return LocalRedirect(retorno!);
    }
}
