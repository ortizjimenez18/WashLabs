using WashLabs.Data.Entities;
using WashLabs.Models.DTOs;

namespace WashLabs.Services.Mappers;

public static class FacturaMapper
{
    public static FacturaResumenDTO ToResumenDTO(Factura factura) =>
        new(factura.FacturaId, factura.Fecha, factura.Cliente.NombreCompleto, factura.Total, factura.ClienteId, factura.SucursalId, factura.TipoDocumento, factura.EstadoFactura?.Nombre ?? "");

    public static FacturaDTO ToDTO(Factura factura) => new(factura.FacturaId, factura.Fecha,
        factura.ClienteId, factura.Cliente.NombreCompleto, InicioMapper.ToDTO(factura.Sucursal),
        factura.EstadoFactura.Nombre,
        factura.DetallesFactura.OrderBy(d => d.DetalleFacturaId).Select(d => new FacturaLineaDTO(
            NombreCatalogo.ParaMostrar(d.Descripcion), d.TipoLinea == "P" ? "Producto" : "Servicio", d.PrecioUnitario,
            d.Cantidad, d.Descuento, d.Subtotal ?? 0m, d.Impuesto ?? 0m, d.Total ?? 0m,
            d.DetalleFacturaId, d.ProductoId, d.PorcentajeImpuesto,
            Editable: (d.TipoLinea == "P" && !(factura.CanjeSeleccionado?.Modo == "P"
                && (factura.CanjeSeleccionado.DetalleFacturaId.HasValue
                    ? factura.CanjeSeleccionado.DetalleFacturaId == d.DetalleFacturaId
                    : factura.CanjeSeleccionado.ProductoId == d.ProductoId && d.Descuento > 0))
                || d.TipoLinea == "S" && d.ServicioId != factura.Cita?.ServicioId),
            EsPremioWashPoints: (factura.CanjeSeleccionado?.Modo is "P" or "S")
                && (factura.CanjeSeleccionado!.DetalleFacturaId.HasValue
                    ? factura.CanjeSeleccionado.DetalleFacturaId == d.DetalleFacturaId
                    : factura.CanjeSeleccionado.Modo == "P" && factura.CanjeSeleccionado.ProductoId == d.ProductoId && d.Descuento > 0
                        || factura.CanjeSeleccionado.Modo == "S" && factura.CanjeSeleccionado.ServicioId == d.ServicioId && d.Descuento > 0),
            Observaciones: d.Observaciones)).ToArray(),
        factura.Subtotal,
        factura.DetallesFactura.GroupBy(d => d.PorcentajeImpuesto).OrderBy(g => g.Key)
            .Select(g => new ImpuestoFacturaDTO(g.Key, g.Sum(d => d.Impuesto ?? 0m))).ToArray(),
        factura.Total, factura.Cliente.Identificacion, factura.TipoDocumento, factura.CitaId,
        factura.TipoDocumento == "PROFORMA" && factura.EstadoFactura.Nombre == "Proforma"
            && factura.Cita?.EstadoCita.Nombre is ("Pendiente" or "Confirmada" or "Reprogramada" or "En proceso"),
        MontoPagado: factura.PagosFactura.Sum(p => p.Monto), CorreoCliente: factura.Cliente.Correo,
        TipoCambio: factura.TipoCambioVenta is > 0 && factura.FechaTipoCambioVenta is { } dia
            ? new TipoCambioVentaDTO(factura.TipoCambioVenta.Value, dia) : null,
        Encargado: factura.EmitidaPorUsuario?.NombreCompleto,
        TieneCanjeWashPoints: factura.Observaciones == CanjeWashPoints.Concepto || factura.CanjeSeleccionado is not null)
        { FechaAtencion = factura.Cita?.Fecha, HoraAtencion = factura.Cita?.HoraInicio,
            Pagos = factura.PagosFactura.OrderBy(p => p.FechaPago).ThenBy(p => p.PagoFacturaId)
                .Select(p => new PagoFacturaDTO(p.MetodoPago.Nombre, p.Monto, p.MontoRecibido, p.Vuelto, p.FechaPago)).ToArray(),
            MetodosPago = factura.PagosFactura.Select(p => p.MetodoPago?.Nombre).OfType<string>().Distinct().ToArray(),
            BeneficioWashPoints = factura.CanjeSeleccionado is { Estado: < 2 } canje ? canje.Beneficio : null,
            ModoCanjeWashPoints = factura.CanjeSeleccionado?.Modo,
            CanjeWashPointsLiberado = factura.CanjeSeleccionado?.Estado == 2 };
}
