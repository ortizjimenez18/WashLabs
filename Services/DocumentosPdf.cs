using System.Globalization;
using Microsoft.Extensions.Localization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using WashLabs.Localization;
using WashLabs.Models.DTOs;

namespace WashLabs.Services;

/// <summary>Documentos imprimibles con los mismos datos autorizados que las vistas.</summary>
public sealed class DocumentosPdf(IWebHostEnvironment entorno, IStringLocalizer<Textos> textos,
    ContenidoOficial contenido)
{
    private const string Tinta = "#141619";
    private const string Gris = "#60656B";
    private const string Borde = "#DDE0E3";
    private static readonly CultureInfo Moneda = CultureInfo.GetCultureInfo("es-CR");
    private string T(string texto) => textos[texto].Value;
    private static string Dinero(decimal monto) => $"₡ {monto.ToString("N2", Moneda)}";

    public byte[] Factura(FacturaDTO factura) => Crear(
        T(factura.TipoDocumento == "PROFORMA" ? "Proforma" : "Factura"), factura.FacturaId,
        factura.Estado, factura.Fecha, columna => DetalleFactura(columna, factura));

    public async Task<byte[]> ReservaAsync(ReservaDTO reserva, FacturaDTO? documento)
    {
        var servicio = await contenido.MostrarAsync("Servicio", reserva.ServicioId, "Nombre", reserva.Servicio, nombreComercial: true);
        var respuestas = new List<(string Pregunta, string Respuesta)>();
        foreach (var respuesta in reserva.Respuestas)
            respuestas.Add((await contenido.MostrarAsync("PreguntaReserva", respuesta.PreguntaId, "Pregunta", respuesta.Pregunta), respuesta.Respuesta));

        return Crear(T("Reserva"), reserva.CitaId, reserva.Estado.Nombre, reserva.FechaCreacion, columna =>
        {
            columna.Item().Element(c => Bloque(c, T("Horario de la reserva"),
                (T("Fecha"), reserva.Fecha.ToString("d", CultureInfo.CurrentUICulture)),
                (T("Horario"), $"{reserva.HoraInicio:HH:mm} - {reserva.HoraFin:HH:mm}"),
                (T("Sucursal"), reserva.Sucursal), (T("Servicio"), servicio)));
            columna.Item().Element(c => Bloque(c, T("Información para el servicio"),
                (T("Cliente"), reserva.Cliente), (T("Correo"), reserva.CorreoCliente),
                (T("Matrícula del vehículo"), reserva.Matricula), (T("Registrada por"), reserva.Responsable),
                (T("Encargado"), reserva.EncargadoAtencion ?? T("Sin asignar")),
                (T("Modalidad de atención"), T(reserva.Modalidad))));
            foreach (var respuesta in respuestas)
                columna.Item().Element(c => Bloque(c, respuesta.Pregunta, ("", respuesta.Respuesta)));
            if (!string.IsNullOrWhiteSpace(reserva.Observaciones))
                columna.Item().Element(c => Bloque(c, T("Observaciones"), ("", reserva.Observaciones)));
            if (documento is not null)
            {
                columna.Item().Text($"{T(documento.TipoDocumento == "PROFORMA" ? "Proforma" : "Factura")} #{documento.FacturaId}").SemiBold().FontSize(14);
                DetalleFactura(columna, documento, incluirDatosCliente: false);
            }
        });
    }

    private byte[] Crear(string titulo, long id, string estado, DateTime fecha, Action<ColumnDescriptor> detalle) =>
        Document.Create(documento => documento.Page(pagina =>
        {
            pagina.Size(PageSizes.A4);
            pagina.Margin(36);
            pagina.DefaultTextStyle(estilo => estilo.FontFamily("Lato").FontSize(9).FontColor(Tinta));
            pagina.Header().PaddingBottom(20).BorderBottom(1).BorderColor(Borde).PaddingBottom(12).Row(fila =>
            {
                fila.ConstantItem(145).Height(82).Image(Path.Combine(entorno.WebRootPath, "images", "marca", "washlabs.png")).FitArea();
                fila.RelativeItem().AlignRight().Column(columna =>
                {
                    columna.Item().Text($"{titulo} #{id}").FontSize(23).SemiBold();
                    columna.Item().PaddingTop(5).Text(T(estado)).FontColor(Gris);
                    columna.Item().Text($"{T("Emisión:")} {fecha.ToString("g", CultureInfo.CurrentUICulture)}").FontColor(Gris);
                });
            });
            pagina.Content().PaddingVertical(12).Column(columna =>
            {
                columna.Spacing(15);
                detalle(columna);
            });
            pagina.Footer().BorderTop(1).BorderColor(Borde).PaddingTop(8).Row(fila =>
            {
                fila.RelativeItem().Text($"WashLabs · {titulo} #{id}").FontSize(8).FontColor(Gris);
                fila.AutoItem().Text(texto =>
                {
                    texto.DefaultTextStyle(e => e.FontSize(8).FontColor(Gris));
                    texto.CurrentPageNumber();
                    texto.Span(" / ");
                    texto.TotalPages();
                });
            });
        })).GeneratePdf();

    private void Bloque(IContainer contenedor, string titulo, params (string Etiqueta, string? Valor)[] campos) =>
        contenedor.Column(columna =>
        {
            columna.Spacing(3);
            columna.Item().Text(titulo).SemiBold().FontSize(11);
            foreach (var campo in campos.Where(c => !string.IsNullOrWhiteSpace(c.Valor)))
                columna.Item().Text(texto =>
                {
                    if (campo.Etiqueta.Length > 0) texto.Span(campo.Etiqueta.TrimEnd(':') + ": ").FontColor(Gris);
                    texto.Span(campo.Valor!);
                });
        });

    private void DetalleFactura(ColumnDescriptor columna, FacturaDTO factura, bool incluirDatosCliente = true)
    {
        if (incluirDatosCliente) columna.Item().Row(fila =>
        {
            fila.RelativeItem().Element(c => Bloque(c, T("Facturado a"),
                (T("Cliente"), factura.Cliente), (T("Correo"), factura.CorreoCliente),
                (T("Identificación:"), factura.IdentificacionCliente ?? T("No registrada"))));
            fila.Spacing(20);
            fila.RelativeItem().Element(c => Bloque(c, factura.NombreNegocio ?? "WashLabs",
                (T("Sucursal"), factura.Sucursal.Nombre), ("", factura.Sucursal.Direccion),
                (T("Teléfono:"), factura.Sucursal.Telefono), (T("Correo"), factura.Sucursal.Correo),
                (T("Encargado:"), factura.Encargado)));
        });
        if (incluirDatosCliente && factura.CitaId.HasValue)
            columna.Item().Text($"{T("Reserva")} #{factura.CitaId}").FontColor(Gris);
        if (incluirDatosCliente && factura.FechaAtencion is { } fechaAtencion)
            columna.Item().Text($"{T("Fecha de atención")}: {fechaAtencion.ToString("d", CultureInfo.CurrentUICulture)}"
                + (factura.HoraAtencion is { } horaAtencion ? $" · {horaAtencion:HH:mm}" : "")).FontColor(Gris);
        columna.Item().Table(tabla =>
        {
            tabla.ColumnsDefinition(c => { c.RelativeColumn(4); c.RelativeColumn(); c.RelativeColumn(1.7f); c.RelativeColumn(1.7f); });
            tabla.Header(cabecera =>
            {
                foreach (var titulo in new[] { "Producto / Servicio", "Cantidad", "Precio unitario", "Subtotal" })
                    cabecera.Cell().Background(Tinta).Padding(8).Text(T(titulo)).FontColor(Colors.White).SemiBold();
            });
            foreach (var linea in factura.Lineas)
            {
                tabla.Cell().Element(Celda).Column(c =>
                {
                    c.Item().Text(contenido.LineaHistorica(linea.Descripcion)).SemiBold();
                    if (!string.IsNullOrWhiteSpace(linea.Observaciones))
                        c.Item().Text($"{T("Observaciones")}: {linea.Observaciones}").FontSize(8).FontColor(Gris);
                    c.Item().Text($"{T("IVA")} {linea.PorcentajeImpuesto.ToString("0.##", Moneda)}%: {Dinero(linea.Impuesto)}").FontSize(8).FontColor(Gris);
                    if (linea.Descuento > 0) c.Item().Text($"{T("Descuentos")}: {Dinero(linea.Descuento)}").FontSize(8).FontColor(Gris);
                });
                tabla.Cell().Element(Celda).AlignRight().Text(linea.Cantidad.ToString("0.##", Moneda));
                tabla.Cell().Element(Celda).AlignRight().Text(Dinero(linea.PrecioUnitario));
                tabla.Cell().Element(Celda).AlignRight().Text(Dinero(linea.Subtotal));
            }
        });
        columna.Item().ShowEntire().AlignRight().Width(290).Column(totales =>
        {
            totales.Spacing(5);
            var descuentos = factura.Lineas.Sum(l => l.Descuento);
            if (descuentos > 0)
            {
                Total(totales, T("Importe antes de descuentos"), Dinero(factura.Subtotal + descuentos));
                Total(totales, T("Descuentos"), "- " + Dinero(descuentos));
            }
            Total(totales, T("Subtotal"), Dinero(factura.Subtotal));
            foreach (var impuesto in factura.Impuestos)
                Total(totales, $"{T("IVA")} ({impuesto.Porcentaje.ToString("0.##", Moneda)}%)", Dinero(impuesto.Monto));
            totales.Item().PaddingVertical(5).BorderTop(1).BorderColor(Tinta).PaddingTop(7).Row(fila =>
            {
                fila.RelativeItem().Text(T("Total a pagar")).SemiBold();
                fila.AutoItem().Text(Dinero(factura.Total)).FontSize(14).SemiBold();
            });
            if (factura.BeneficioWashPoints is > 0)
                Total(totales, T("Beneficio WashPoints"), Dinero(factura.BeneficioWashPoints.Value));
            if (factura.TipoCambio is { Valor: > 0 } tasa)
            {
                Total(totales, T("Equivalente en dólares"), $"USD {tasa.Equivalente(factura.Total).ToString("N2", Moneda)}");
                totales.Item().Text($"{T("Tipo de cambio de venta · Hacienda")}: {Dinero(tasa.Valor)} · {tasa.Fecha:d}").FontSize(8).FontColor(Gris);
            }
            if (factura.TipoDocumento == "FACTURA")
            {
                Total(totales, T("Pagos registrados"), Dinero(factura.MontoPagado));
                foreach (var pago in factura.Pagos.Where(p => p.Metodo == "Efectivo" && p.MontoRecibido.HasValue))
                {
                    Total(totales, T("Monto recibido en efectivo"), Dinero(pago.MontoRecibido!.Value));
                    if (pago.Vuelto.HasValue) Total(totales, T("Vuelto"), Dinero(pago.Vuelto.Value));
                }
                Total(totales, T("Saldo pendiente"), Dinero(Math.Max(0, factura.Total - factura.MontoPagado)));
                if (factura.MetodosPago.Count > 0)
                    Total(totales, T("Método de pago"), string.Join(", ", factura.MetodosPago.Select(T)));
            }
        });
        if (factura.TieneCanjeWashPoints && (factura.CanjeWashPointsLiberado || factura.Estado == "Anulada"))
            columna.Item().Text($"WashPoints · {T("Canje liberado")}").FontColor(Gris);
        if (factura.TipoDocumento == "PROFORMA")
            columna.Item().Text(T("Proforma de la orden. La factura definitiva se emite al completar la reserva.")).FontColor(Gris);
        else if (factura.MontoPagado == 0)
            columna.Item().Text(T("Documento emitido. La emisión de esta factura no acredita un pago.")).FontColor(Gris);
    }

    private static IContainer Celda(IContainer c) => c.ShowEntire().BorderBottom(0.5f).BorderColor(Borde).PaddingVertical(9).PaddingHorizontal(6);
    private static void Total(ColumnDescriptor columna, string etiqueta, string valor) => columna.Item().Row(fila =>
    {
        fila.RelativeItem().Text(etiqueta);
        fila.RelativeItem().AlignRight().Text(valor);
    });
}
