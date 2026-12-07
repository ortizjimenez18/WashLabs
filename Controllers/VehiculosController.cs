using Microsoft.AspNetCore.Mvc;
using WashLabs.Services.Interfaces;
using WashLabs.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Localization;
using WashLabs.Localization;
using WashLabs.Models;
namespace WashLabs.Controllers;

[Authorize(Roles = "Cliente,Encargado,Administrador")]
public sealed class VehiculosController(IOperacionService operaciones, IStringLocalizer<Textos> textos) : Controller
{
    private void ValidarMarca(RegistroVehiculoViewModel model)
    {
        // El formulario envía la selección y el texto alternativo. El DTO recibe la marca resuelta.
        ModelState.Remove("Vehiculo.Marca");
        if (model.SeleccionMarca == RegistroVehiculoViewModel.OpcionOtraMarca)
        {
            var marca = model.OtraMarca?.Trim();
            if (marca is not { Length: >= 1 and <= 60 })
                ModelState.AddModelError(nameof(model.OtraMarca), textos["Escribí una marca de 1 a 60 caracteres."].Value);
            else if (marca.Equals(RegistroVehiculoViewModel.OpcionOtraMarca, StringComparison.OrdinalIgnoreCase)
                || marca.Equals("Otra marca", StringComparison.OrdinalIgnoreCase)
                || marca.Equals("Other make", StringComparison.OrdinalIgnoreCase)
                || marca.Equals("Autre marque", StringComparison.OrdinalIgnoreCase))
                ModelState.AddModelError(nameof(model.OtraMarca), textos["Escribí el nombre de la marca del vehículo."].Value);
            else
                model.Vehiculo.Marca = marca;
        }
        else if (model.SeleccionMarca is { } seleccion && RegistroVehiculoViewModel.Marcas.Contains(seleccion))
            model.Vehiculo.Marca = seleccion;
        else
            ModelState.AddModelError(nameof(model.SeleccionMarca), textos["Seleccioná una marca."].Value);
    }

    private int? ClienteActual => User.IsInRole("Cliente") ? User.Id() : null;
    private async Task<IReadOnlyList<WashLabs.Models.DTOs.ClienteOpcionDTO>> Clientes(CancellationToken ct) =>
        (await operaciones.ClientesAsync(ct)).Where(c => !ClienteActual.HasValue || c.ClienteId == ClienteActual).ToArray();
    public async Task<IActionResult> Index(CancellationToken ct) => View(await operaciones.VehiculosAsync(ct, ClienteActual));
    [HttpGet]
    public async Task<IActionResult> Detalle(int id, CancellationToken ct) =>
        await operaciones.VehiculoAsync(id, ClienteActual, ct) is { } vehiculo ? View(vehiculo) : NotFound();

    [HttpGet]
    public async Task<IActionResult> Editar(int id, CancellationToken ct)
    {
        var actual = await operaciones.VehiculoAsync(id, ClienteActual, ct);
        if (actual is null) return NotFound();
        ViewData["VehiculoId"] = id;
        var marcaDeLista = RegistroVehiculoViewModel.Marcas.Contains(actual.Marca);
        return View("Crear", new RegistroVehiculoViewModel {
            SeleccionMarca = marcaDeLista ? actual.Marca : RegistroVehiculoViewModel.OpcionOtraMarca,
            OtraMarca = marcaDeLista ? null : actual.Marca,
            Clientes = [new(actual.ClienteId, actual.Cliente)],
            Vehiculo = new() { ClienteId = actual.ClienteId, Matricula = actual.Matricula,
                Marca = actual.Marca, Modelo = actual.Modelo, Anio = actual.Anio,
                Color = actual.Color, CategoriaTamano = actual.CategoriaTamano } });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, RegistroVehiculoViewModel model, CancellationToken ct)
    {
        var actual = await operaciones.VehiculoAsync(id, ClienteActual, ct);
        if (actual is null) return NotFound();
        model.Vehiculo.ClienteId = actual.ClienteId;
        ModelState.Remove("Vehiculo.ClienteId");
        ValidarMarca(model);
        if (ModelState.IsValid)
        {
            var resultado = await operaciones.EditarVehiculoAsync(id, model.Vehiculo, ClienteActual, ct);
            if (resultado.Exito)
            {
                TempData["Mensaje"] = "Vehículo actualizado correctamente.";
                return RedirectToAction(nameof(Detalle), new { id });
            }
            ModelState.AddModelError("", resultado.Error ?? "No se pudo actualizar el vehículo.");
        }
        ViewData["VehiculoId"] = id;
        model.Clientes = [new(actual.ClienteId, actual.Cliente)];
        return View("Crear", model);
    }
    [HttpGet]
    public async Task<IActionResult> Crear(CancellationToken ct) =>
        View(new RegistroVehiculoViewModel { Clientes = await Clientes(ct), Vehiculo = new() { ClienteId = ClienteActual ?? 0 } });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(RegistroVehiculoViewModel model, CancellationToken ct)
    {
        if (ClienteActual.HasValue) { model.Vehiculo.ClienteId = ClienteActual.Value; ModelState.Remove("Vehiculo.ClienteId"); }
        ValidarMarca(model);
        if (ModelState.IsValid)
        {
            var resultado = await operaciones.RegistrarVehiculoAsync(model.Vehiculo, ct);
            if (resultado.Exito)
            {
                TempData["Mensaje"] = "Vehículo registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", resultado.Error ?? "No se pudo registrar el vehículo.");
        }
        model.Clientes = await Clientes(ct);
        return View(model);
    }
}
