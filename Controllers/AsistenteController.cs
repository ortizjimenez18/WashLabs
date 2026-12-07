using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using WashLabs.Localization;
using WashLabs.Models.DTOs;
using WashLabs.Services.Interfaces;
namespace WashLabs.Controllers;
public sealed class AsistenteController(IOperacionService operaciones, IStringLocalizer<Textos> textos, ContenidoOficial contenido) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct) => View(await CategoriasLocalizadasAsync(ct));
    [HttpGet]
    public async Task<IActionResult> Categorias(CancellationToken ct) =>
        Json(await CategoriasLocalizadasAsync(ct));

    [HttpGet]
    public async Task<IActionResult> Consulta(int id, CancellationToken ct)
    {
        if (!ModelState.IsValid) return BadRequest();
        var pregunta = await operaciones.PreguntaAsync(id, ct);
        return pregunta is null ? NotFound() : Json(await LocalizarAsync(pregunta));
    }
    public async Task<IActionResult> Pregunta(int id, CancellationToken ct)
    {
        if (!ModelState.IsValid) return BadRequest();
        var pregunta = await operaciones.PreguntaAsync(id, ct);
        return pregunta is null ? NotFound() : View(await LocalizarAsync(pregunta));
    }

    private async Task<CategoriaAsistenteDTO[]> CategoriasLocalizadasAsync(CancellationToken ct)
    {
        var categorias = await operaciones.CategoriasAsistenteAsync(ct);
        var resultado = new List<CategoriaAsistenteDTO>();
        foreach (var categoria in categorias)
            resultado.Add(categoria with
            {
                Nombre = await contenido.MostrarAsync("CategoriaAsistente", categoria.CategoriaId, "Nombre", categoria.Nombre),
                Descripcion = categoria.Descripcion is { } descripcion
                    ? await contenido.MostrarAsync("CategoriaAsistente", categoria.CategoriaId, "Descripcion", descripcion) : null
            });
        return resultado.ToArray();
    }

    private async Task<PreguntaAsistenteDTO> LocalizarAsync(PreguntaAsistenteDTO pregunta)
    {
        var opciones = new List<OpcionAsistenteDTO>();
        foreach (var opcion in pregunta.Opciones)
        {
            opciones.Add(opcion with
            {
                Texto = await contenido.MostrarAsync("OpcionAsistente", opcion.OpcionId, "Texto", opcion.Texto),
                Respuesta = opcion.Respuesta is { } respuesta
                    ? await contenido.MostrarAsync("OpcionAsistente", opcion.OpcionId, "Respuesta", respuesta) : null
            });
        }
        return pregunta with
        {
            Categoria = textos[pregunta.Categoria],
            Pregunta = await contenido.MostrarAsync("PreguntaAsistente", pregunta.PreguntaId, "Pregunta", pregunta.Pregunta),
            Opciones = opciones
        };
    }
}
