using Microsoft.AspNetCore.Mvc;
using WashLabs.Services.Interfaces;
using WashLabs.ViewModels;
using Microsoft.AspNetCore.Authorization;
using WashLabs.Models;
using WashLabs.Models.DTOs;
namespace WashLabs.Controllers;
[Authorize]
public sealed class WashPointsController(IOperacionService operaciones, IProductoService productos, IReservaService reservas,
    IFacturaService facturas) : Controller
{
    public async Task<IActionResult> Index(int? clienteId, CancellationToken ct)
    {
        if (!ModelState.IsValid) return BadRequest();
        var clientes = await operaciones.ClientesAsync(ct);
        if (User.IsInRole("Cliente")) { clienteId = User.Id(); clientes = clientes.Where(c => c.ClienteId == clienteId).ToArray(); }
        if (!clienteId.HasValue && clientes.Count == 1) clienteId = clientes[0].ClienteId;
        if (clienteId.HasValue && !clientes.Any(c => c.ClienteId == clienteId.Value)) return NotFound();
        var puntos = clienteId.HasValue ? await operaciones.WashPointsAsync(ct, clienteId) : [];
        var premios = User.IsInRole("Cliente") && puntos.Any(p => p.RecompensaDisponible)
            ? await PremiosAsync(ct) : [];
        return View(new WashPointsIndexViewModel(clientes, clienteId, puntos) { Premios = premios });
    }

    [HttpGet, Authorize(Roles = "Cliente")]
    public async Task<IActionResult> Elegir(int vehiculoId, string modo, string? premio, bool compra, CancellationToken ct)
    {
        if (!ModelState.IsValid || !(await operaciones.WashPointsAsync(ct, User.Id()))
            .Any(p => p.Vehiculo.VehiculoId == vehiculoId && p.RecompensaDisponible)) return NotFound();
        if (modo == "D")
            return compra
                ? RedirectToAction("CanjearCompra", "Facturacion", new { vehiculoId, recompensa = "D" })
                : RedirectToAction("Crear", "Reservas", new { vehiculoId, recompensa = "D" });
        var tipoEsperado = modo switch { "P" => "Producto", "S" => "Servicio", _ => null };
        var eleccion = tipoEsperado is null ? null : (await PremiosAsync(ct))
            .FirstOrDefault(p => p.Tipo == tipoEsperado && $"{p.Codigo}|{p.SucursalId}" == premio);
        if (eleccion is null)
        {
            TempData["Mensaje"] = "Seleccioná un premio disponible.";
            return RedirectToAction(nameof(Index));
        }
        if (modo == "S" && eleccion.SucursalId.HasValue)
            return RedirectToAction("Crear", "Reservas", new { vehiculoId, recompensa = eleccion.Codigo,
                sucursalId = eleccion.SucursalId, servicioId = int.Parse(eleccion.Codigo[2..], System.Globalization.CultureInfo.InvariantCulture) });
        var productoId = int.Parse(eleccion.Codigo[2..], System.Globalization.CultureInfo.InvariantCulture);
        var proforma = await facturas.ReservarPremioProformaAsync(User.Id(), vehiculoId, productoId, ct);
        return proforma.HasValue
            ? RedirectToAction("Detalle", "Facturacion", new { id = proforma.Value })
            : RedirectToAction("CanjearCompra", "Facturacion", new { vehiculoId, recompensa = eleccion.Codigo });
    }

    private async Task<IReadOnlyList<PremioWashPoints>> PremiosAsync(CancellationToken ct)
    {
        var premios = (await productos.ListarAsync(null, null, ct))
            .Where(p => p.Precio is > 0 and <= CanjeWashPoints.Limite)
            .Select(p => new PremioWashPoints($"P:{p.ProductoId}", p.Nombre, "Producto", p.Precio)).ToList();
        var formulario = await reservas.FormularioAsync(User.Id(), ct);
        if (formulario is null) return premios;
        foreach (var sucursal in formulario.Sucursales)
        {
            var sede = sucursal.SucursalId == formulario.SucursalId ? formulario
                : await reservas.FormularioAsync(User.Id(), ct, sucursal.SucursalId);
            if (sede is null) continue;
            premios.AddRange(sede.Servicios.Where(s => s.Precio is > 0 and <= CanjeWashPoints.Limite)
                .Select(s => new PremioWashPoints($"S:{s.ServicioId}", s.Nombre, "Servicio", s.Precio, sucursal.SucursalId)
                    { Sucursal = sucursal.Nombre }));
        }
        return premios;
    }
}
