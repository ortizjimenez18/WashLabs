using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.Extensions.Localization;

namespace WashLabs.Localization;

public sealed class NombresDeCampos(IStringLocalizer<Textos> textos) : IDisplayMetadataProvider
{
    public void CreateDisplayMetadata(DisplayMetadataProviderContext context)
    {
        if (context.Key.MetadataKind != ModelMetadataKind.Property)
        {
            return;
        }

        var nombre = context.DisplayMetadata.DisplayName;
        var propiedad = context.Key.Name;
        context.DisplayMetadata.DisplayName = () =>
        {
            var original = nombre?.Invoke() ?? propiedad;
            return string.IsNullOrEmpty(original) ? original : textos[original].Value;
        };
    }
}
