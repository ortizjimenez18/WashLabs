using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Localization;

namespace WashLabs.Localization;

public sealed class FiltroMensajes(IStringLocalizer<Textos> textos) : IResultFilter
{
    public void OnResultExecuting(ResultExecutingContext context)
    {
        if (context.Result is not ViewResult)
        {
            return;
        }

        foreach (var entrada in context.ModelState.Values)
        {
            for (var i = 0; i < entrada.Errors.Count; i++)
            {
                var error = entrada.Errors[i];
                if (error.Exception is null && !string.IsNullOrEmpty(error.ErrorMessage))
                {
                    var localizado = textos[error.ErrorMessage];
                    if (!localizado.ResourceNotFound && localizado.Value != error.ErrorMessage)
                    {
                        entrada.Errors[i] = new ModelError(localizado.Value);
                    }
                }
            }
        }
    }

    public void OnResultExecuted(ResultExecutedContext context) { }
}
