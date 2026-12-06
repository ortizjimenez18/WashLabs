using Microsoft.AspNetCore.Localization;

namespace WashLabs.Localization;

// Configuración compartida por el middleware, el controlador y el selector de idiomas.
public static class Idiomas
{
    // Cultura inicial y cultura de trabajo para interpretar números y fechas en el servidor.
    public const string Predeterminado = "es-CR";

    // El código identifica el recurso .resx; el nombre y la bandera se muestran en el menú.
    public static IReadOnlyList<(string Codigo, string Nombre, string Bandera)> Disponibles { get; } =
        Array.AsReadOnly(new[]
        {
            (Predeterminado, "Español", "cr"),
            ("en-US", "English", "us"),
            ("fr-FR", "Français", "fr")
        });

    public static void Configurar(RequestLocalizationOptions opciones)
    {
        // CurrentCulture permanece en es-CR para mantener el tratamiento de datos.
        // CurrentUICulture admite los tres idiomas y determina los textos de la interfaz.
        opciones.SetDefaultCulture(Predeterminado)
            .AddSupportedCultures(Predeterminado)
            .AddSupportedUICultures(Disponibles.Select(idioma => idioma.Codigo).ToArray());
        // Solo la cookie determina la preferencia; no se toma del idioma del navegador ni de la URL.
        opciones.RequestCultureProviders = [new CookieRequestCultureProvider()];
    }
}
