using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;

namespace WashLabs.Localization;

// Complementa i18n: interpreta importes de formularios sin depender del idioma de la interfaz.
// Solo interviene en decimal y decimal?; los demás tipos utilizan los binders habituales de MVC.
public sealed class DecimalFormularioProvider : IModelBinderProvider
{
    public IModelBinder? GetBinder(ModelBinderProviderContext context)
    {
        if (context.Metadata.UnderlyingOrModelType != typeof(decimal)
            || context.BindingInfo.BinderType is not null
            || context.BindingInfo.BindingSource?.IsGreedy == true)
        {
            return null;
        }

        var estandar = new DecimalModelBinder(NumberStyles.Float | NumberStyles.AllowThousands,
            context.Services.GetRequiredService<ILoggerFactory>());
        return new DecimalFormularioBinder(estandar);
    }

    private sealed class DecimalFormularioBinder(IModelBinder estandar) : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext context)
        {
            var entrada = context.ValueProvider.GetValue(context.ModelName);

            // Los clientes HTML pueden enviar un punto decimal sin el marcador __Invariant.
            if (entrada.Culture?.Name == Idiomas.Predeterminado && entrada.FirstValue is { } texto && texto.Contains('.')
                && decimal.TryParse(texto, NumberStyles.Float, CultureInfo.InvariantCulture, out var importe))
            {
                context.ModelState.SetModelValue(context.ModelName, entrada);
                context.Result = ModelBindingResult.Success(importe);
                return Task.CompletedTask;
            }

            return estandar.BindModelAsync(context);
        }
    }
}
