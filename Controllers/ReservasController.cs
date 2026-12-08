using Microsoft.AspNetCore.Mvc;
using WashLabs.Services.Interfaces;
using WashLabs.Models.DTOs;
using WashLabs.ViewModels;
using Microsoft.AspNetCore.Authorization;
using WashLabs.Models;

namespace WashLabs.Controllers;

[Authorize(Roles = "Cliente,Encargado,Administrador")]
public sealed class ReservasController(IReservaService reservas, IOperacionService operaciones, IFacturaService facturas,
    WashLabs.Services.TipoCambioHacienda hacienda, IProductoService productos,
    WashLabs.Services.DocumentosPdf documentosPdf, IServicioService catalogoServicios) : Controller
{
    // Para evaluar otra sucursal desde una sesión administrativa, indicar aquí su encargado.
    internal const int EncargadoDePruebaId = 0;
    private int EncargadoUsuarioId => User.IsInRole("Administrador") && EncargadoDePruebaId > 0
        ? EncargadoDePruebaId : User.Id();

    [HttpGet, ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Pdf(long id, CancellationToken ct)
    {
        if (!ModelState.IsValid) return BadRequest();
        var reserva = User.IsInRole("Cliente") ? await reservas.ObtenerClienteAsync(id, User.Id(), ct)
            : await reservas.ObtenerAsync(id, EncargadoUsuarioId, ct);
        if (reserva is null) return NotFound();
        var documento = reserva.FacturaId.HasValue ? await facturas.ObtenerAsync(reserva.FacturaId.Value, ct, User.Id()) : null;
        return File(await documentosPdf.ReservaAsync(reserva, documento), "application/pdf", $"WashLabs-Reserva-{id}.pdf");
    }

    private async Task<bool> CargarFormulario(CrearReservaViewModel model, CancellationToken ct)
    {
        model.Formulario = await reservas.FormularioAsync(EncargadoUsuarioId, ct, model.Reserva.SucursalId > 0 ? model.Reserva.SucursalId : null);
        if (model.Formulario is null) return false;
        model.Reserva.SucursalId = model.Formulario.SucursalId;
        model.Clientes = await operaciones.ClientesAsync(ct);
        if (User.IsInRole("Cliente")) model.Clientes = model.Clientes.Where(c => c.ClienteId == User.Id()).ToArray();
        var tarjetas = await operaciones.WashPointsAsync(ct, User.IsInRole("Cliente") ? User.Id() : null);
        model.Vehiculos = tarjetas.Select(t => t.Vehiculo).ToArray();
        if (model.Reserva.Recompensa?.StartsWith("P:", StringComparison.Ordinal) == true &&
            int.TryParse(model.Reserva.Recompensa.AsSpan(2), out var premioId))
            model.Premio = (await productos.ObtenerAsync(premioId, ct))?.Nombre;
        else if (model.Reserva.Recompensa?.StartsWith("S:", StringComparison.Ordinal) == true &&
            int.TryParse(model.Reserva.Recompensa.AsSpan(2), out var servicioId))
            model.Premio = model.Formulario.Servicios.FirstOrDefault(s => s.ServicioId == servicioId)?.Nombre;
        if (model.Reserva.Fecha.HasValue && model.Reserva.ServicioId > 0)
            model.Horarios = await reservas.HorariosAsync(EncargadoUsuarioId, model.Reserva.ServicioId, model.Reserva.Fecha.Value, ct, model.Reserva.SucursalId);
        return true;
    }

    [HttpGet]
    public async Task<IActionResult> Crear(int? servicioId, int? sucursalId, CancellationToken ct, int? vehiculoId = null, string? recompensa = null)
    {
        var model = new CrearReservaViewModel();
        model.Reserva.SucursalId = sucursalId ?? 0;
        if (User.IsInRole("Cliente")) model.Reserva.Recompensa = recompensa;
        if (!await CargarFormulario(model, ct)) return NotFound();
        if (model.Clientes.Count == 1) model.Reserva.ClienteId = model.Clientes[0].ClienteId;
        var propios = model.Vehiculos.Where(v => v.ClienteId == model.Reserva.ClienteId).ToArray();
        if (propios.Length == 1) model.Reserva.VehiculoId = propios[0].VehiculoId;
        if (User.IsInRole("Cliente") && vehiculoId.HasValue && propios.Any(v => v.VehiculoId == vehiculoId))
            model.Reserva.VehiculoId = vehiculoId.Value;
        else model.Reserva.Recompensa = null;
        if (servicioId.HasValue && model.Formulario!.Servicios.Any(s => s.ServicioId == servicioId.Value))
            model.Reserva.ServicioId = servicioId.Value;
        model.Reserva.Respuestas = model.Formulario!.Preguntas.Select(p => new CrearRespuestaReservaDTO { PreguntaId = p.PreguntaId }).ToList();
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Disponibilidad(int servicioId, DateOnly fecha, int sucursalId, CancellationToken ct)
    {
        if (!ModelState.IsValid || servicioId <= 0) return BadRequest();
        return Json((await reservas.HorariosAsync(EncargadoUsuarioId, servicioId, fecha, ct, sucursalId)).Select(h => h.ToString("HH:mm")));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(CrearReservaViewModel model, CancellationToken ct)
    {
        if (User.IsInRole("Cliente")) { model.Reserva.ClienteId = User.Id(); ModelState.Remove("Reserva.ClienteId"); }
        if (ModelState.IsValid)
        {
            var resultado = await reservas.CrearAsync(model.Reserva, EncargadoUsuarioId, ct, EncargadoUsuarioId);
            if (resultado.Exito)
            {
                TempData["Mensaje"] = "Reserva registrada correctamente con su proforma. Puedes consultarla en Facturación.";
                return RedirectToAction(nameof(Detalle), new { id = resultado.CitaId });
            }
            ModelState.AddModelError("", resultado.Error ?? "No se pudo registrar la reserva.");
        }
        if (!await CargarFormulario(model, ct)) return NotFound();
        // Se reconstruyen los identificadores de preguntas desde la BD, preservando solo sus respuestas.
        model.Reserva.Respuestas = model.Formulario!.Preguntas.Select(p => new CrearRespuestaReservaDTO {
            PreguntaId = p.PreguntaId, Respuesta = model.Reserva.Respuestas.FirstOrDefault(r => r.PreguntaId == p.PreguntaId)?.Respuesta ?? "" }).ToList();
        foreach (var key in ModelState.Keys.Where(k => k.EndsWith(".PreguntaId", StringComparison.Ordinal)).ToArray()) ModelState.Remove(key);
        return View(model);
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken, string? cliente = null, DateOnly? fecha = null, string? estado = null, string? tipoLavado = null, int? servicioId = null)
    {
        if (User.IsInRole("Cliente")) return View(await reservas.ListarClienteAsync(User.Id(), cancellationToken));
        if (!ModelState.IsValid) return BadRequest();
        ViewData["ServiciosFiltro"] = await catalogoServicios.ListarAsync(cancellationToken);
        var historial = await reservas.ListarAsync(EncargadoUsuarioId, cancellationToken, cliente, fecha, estado, tipoLavado, servicioId);
        return historial is null ? NotFound("El usuario no tiene acceso al historial de reservas.") : View(historial);
    }

    public async Task<IActionResult> Detalle(long id, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return BadRequest();
        var reserva = User.IsInRole("Cliente") ? await reservas.ObtenerClienteAsync(id, User.Id(), cancellationToken)
            : await reservas.ObtenerAsync(id, EncargadoUsuarioId, cancellationToken);
        if (reserva is not null)
        {
            ViewData["Vehiculos"] = await operaciones.VehiculosAsync(cancellationToken, reserva.ClienteId);
            if (reserva.FacturaId.HasValue)
                ViewData["Documento"] = await facturas.ObtenerAsync(reserva.FacturaId.Value, cancellationToken, User.Id());
            if (User.IsInRole("Encargado"))
                ViewData["ServiciosReprogramar"] = (await reservas.FormularioAsync(User.Id(), cancellationToken))?.Servicios;
        }
        return reserva is null ? NotFound() : View(reserva);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Encargado,Administrador")]
    public async Task<IActionResult> IniciarAtencion(long id, CancellationToken ct)
    {
        if (!ModelState.IsValid) return BadRequest();
        if (await reservas.ObtenerAsync(id, EncargadoUsuarioId, ct) is null) return NotFound();
        TempData["Mensaje"] = await reservas.IniciarAtencionAsync(id, EncargadoUsuarioId, ct)
            ? "Atención iniciada. La reserva está En proceso."
            : "No se pudo iniciar la atención. Revisa la confirmación y el estado de la reserva.";
        return RedirectToAction(nameof(Detalle), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Encargado,Administrador")]
    public async Task<IActionResult> Completar(long id, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return BadRequest();
        if (!await operaciones.CompletarCitaAsync(id, EncargadoUsuarioId, cancellationToken, await hacienda.VentaAsync(cancellationToken)))
        {
            TempData["Mensaje"] = "No se pudo completar el servicio. Revisa el estado, el vehículo y los permisos; si otra operación está en curso, intenta nuevamente.";
            return RedirectToAction(nameof(Detalle), new { id });
        }
        TempData["Mensaje"] = "Servicio completado y factura emitida.";
        return RedirectToAction(nameof(Detalle), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Encargado,Administrador")]
    public async Task<IActionResult> AsignarVehiculo(long id, int vehiculoId, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return BadRequest();
        if (!await operaciones.AsignarVehiculoAsync(id, vehiculoId, EncargadoUsuarioId, cancellationToken))
            return NotFound();
        TempData["Mensaje"] = "Vehículo actualizado.";
        return RedirectToAction(nameof(Detalle), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirmar(long id, CancellationToken ct)
    {
        if (!ModelState.IsValid) return BadRequest();
        var reserva = User.IsInRole("Cliente") ? await reservas.ObtenerClienteAsync(id, User.Id(), ct)
            : await reservas.ObtenerAsync(id, User.Id(), ct);
        if (reserva is null) return NotFound();
        TempData["Mensaje"] = await reservas.ConfirmarAsync(id, User.Id(), ct)
            ? "Cita confirmada."
            : "Esta cita ya no se puede confirmar.";
        return RedirectToAction(nameof(Detalle), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Cliente,Encargado")]
    public async Task<IActionResult> Cancelar(long id, CancellationToken ct)
    {
        if (!ModelState.IsValid) return BadRequest();
        var cliente = User.IsInRole("Cliente");
        var reserva = cliente ? await reservas.ObtenerClienteAsync(id, User.Id(), ct) : await reservas.ObtenerAsync(id, User.Id(), ct);
        if (reserva is null) return NotFound();
        TempData["Mensaje"] = !DisponibilidadReserva.DentroDelPlazoDeCancelacion(
                reserva.Fecha.ToDateTime(reserva.HoraInicio), DisponibilidadReserva.Ahora, cliente)
            ? (cliente ? "El plazo para cancelar vence 24 horas antes de la cita." : "El plazo para cancelar vence 10 minutos antes de la cita.")
            : await operaciones.CancelarCitaAsync(id, User.Id(), ct)
                ? "Reserva cancelada. Su proforma se conserva anulada."
                : "No se pudo cancelar. Revisa el plazo y el estado de la cita.";
        return RedirectToAction(nameof(Detalle), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Encargado")]
    public async Task<IActionResult> Reprogramar(long id, DateOnly? fecha, TimeOnly? hora, CancellationToken ct, int? servicioId = null)
    {
        if (await reservas.ObtenerAsync(id, User.Id(), ct) is not { } reserva) return NotFound();
        TempData["Mensaje"] = ModelState.IsValid &&
            await reservas.ReprogramarAsync(id, User.Id(), fecha ?? reserva.Fecha, hora ?? reserva.HoraInicio, ct, servicioId)
            ? "Reserva reprogramada correctamente."
            : "No se pudo reprogramar la reserva. Revisa la fecha, el horario y el estado.";
        return RedirectToAction(nameof(Detalle), new { id });
    }
}
