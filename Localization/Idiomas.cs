using Microsoft.AspNetCore.Localization;

namespace WashLabs.Localization;

public static class Idiomas
{
    public const string Predeterminado = "es-CR";

    public static IReadOnlyList<(string Codigo, string Nombre, string Bandera)> Disponibles { get; } =
        Array.AsReadOnly(new[]
        {
            (Predeterminado, "Español", "cr"),
            ("en-US", "English", "us"),
            ("fr-FR", "Français", "fr")
        });

    public static void Configurar(RequestLocalizationOptions opciones)
    {
        opciones.SetDefaultCulture(Predeterminado)
            .AddSupportedCultures(Predeterminado)
            .AddSupportedUICultures(Disponibles.Select(idioma => idioma.Codigo).ToArray());
        opciones.RequestCultureProviders = [new CookieRequestCultureProvider()];
    }
}
