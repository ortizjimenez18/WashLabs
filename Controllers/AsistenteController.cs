using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using WashLabs.Localization;
using WashLabs.Models.DTOs;
using WashLabs.Services.Interfaces;
namespace WashLabs.Controllers;
public sealed class AsistenteController(IOperacionService operaciones, IStringLocalizer<Textos> textos) : Controller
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
        return pregunta is null ? NotFound() : Json(Localizar(pregunta));
    }
    public async Task<IActionResult> Pregunta(int id, CancellationToken ct)
    {
        if (!ModelState.IsValid) return BadRequest();
        var pregunta = await operaciones.PreguntaAsync(id, ct);
        return pregunta is null ? NotFound() : View(Localizar(pregunta));
    }

    private async Task<CategoriaAsistenteDTO[]> CategoriasLocalizadasAsync(CancellationToken ct) =>
        (await operaciones.CategoriasAsistenteAsync(ct)).Select(categoria => categoria with
        {
            Nombre = textos[categoria.Nombre],
            Descripcion = LocalizarOpcional(categoria.Descripcion)
        }).ToArray();

    private PreguntaAsistenteDTO Localizar(PreguntaAsistenteDTO pregunta) => pregunta with
    {
        Categoria = textos[pregunta.Categoria],
        Pregunta = textos[pregunta.Pregunta],
        Opciones = pregunta.Opciones.Select(opcion => opcion with
        {
            Texto = textos[opcion.Texto],
            Respuesta = LocalizarOpcional(opcion.Respuesta)
        }).ToArray()
    };

    private string? LocalizarOpcional(string? valor) =>
        string.IsNullOrWhiteSpace(valor) ? valor : textos[valor].Value;
}
