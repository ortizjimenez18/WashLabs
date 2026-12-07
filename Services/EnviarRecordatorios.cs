using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Localization;
using System.Globalization;
using WashLabs.Data.Entities;
using WashLabs.Data.Repositories;
using WashLabs.Models.DTOs;
using WashLabs.Localization;

namespace WashLabs.Services;

// Opciones enlazadas con la sección Recordatorios de la configuración de la aplicación.
public sealed class RecordatoriosOpciones
{
    // Controla si el servicio en segundo plano inicia la programación de envíos.
    public bool Habilitado { get; set; }
    // Expresión de cinco campos: minuto, hora, día del mes, mes y día de la semana.
    // El valor predeterminado ejecuta el proceso diariamente a las 08:00 de Costa Rica.
    public string Cron { get; set; } = "0 8 * * *";
    // URL pública HTTP o HTTPS usada para construir el enlace al detalle de la reserva.
    public string UrlAplicacion { get; set; } = "";
    // Servidor y puerto para la entrega SMTP; la entrega real habilita SSL/TLS.
    public string ServidorSmtp { get; set; } = "smtp.gmail.com";
    public int PuertoSmtp { get; set; } = 587;
    // Dirección del remitente, utilizada también como usuario de autenticación SMTP.
    public string Correo { get; set; } = "";
    // Credencial SMTP suministrada mediante la configuración del entorno.
    public string ClaveSmtp { get; set; } = "";
    // Si se indica una carpeta, guarda los correos como archivos en lugar de enviarlos por red.
    public string? CarpetaDemostracion { get; set; }
}

// Coordina la selección de reservas de mañana y la entrega individual de sus recordatorios.
public sealed class EnviarRecordatorios(RecordatorioRepository repo, IOptions<RecordatoriosOpciones> opciones,
    ILogger<EnviarRecordatorios> logger, IStringLocalizer<Textos> textos, IConfiguration configuracion, ContenidoOficial? contenido = null)
{
    public async Task EjecutarAsync(CancellationToken ct)
    {
        var config = opciones.Value;
        // Valida los datos comunes antes de consultar reservas. La demostración no requiere clave SMTP.
        if (!Uri.TryCreate(config.UrlAplicacion, UriKind.Absolute, out var url) || url.Scheme is not ("http" or "https") ||
            !MailAddress.TryCreate(config.Correo, out var remitente) ||
            (string.IsNullOrWhiteSpace(config.CarpetaDemostracion) && string.IsNullOrWhiteSpace(config.ClaveSmtp)))
            throw new InvalidOperationException("Configura la URL, el remitente y el medio de entrega de recordatorios.");

        // Usa la fecha local de Costa Rica y una misma marca de tiempo para todo el lote.
        var ahora = DisponibilidadReserva.Ahora;
        var fecha = DateOnly.FromDateTime(ahora).AddDays(1);
        var candidatos = await repo.CitasPorNotificarAsync(fecha, ct);
        var enviados = 0;
        foreach (var id in candidatos)
        {
            try
            {
                // El repositorio vuelve a validar la reserva y coordina la marca con el envío.
                // Solo cuenta las reservas que se entregaron y cuya transacción se confirmó.
                if (await repo.NotificarAsync(id, fecha, ahora, (cita, token) => EnviarAsync(cita, url, remitente, token), ct))
                    enviados++;
            }
            catch (Exception ex) when (!ct.IsCancellationRequested)
            {
                // Un fallo individual permite seguir con las demás reservas; la cancelación se propaga.
                // Registra el tipo de error sin incluir credenciales ni el contenido del correo.
                logger.LogWarning("Falló el recordatorio de la reserva #{CitaId} ({TipoError}).", id, ex.GetType().Name);
            }
        }
        // Resume el resultado del lote para poder revisar la ejecución programada.
        logger.LogInformation("Recordatorios para {Fecha}: {Enviados} de {Candidatos} procesados.", fecha, enviados, candidatos.Count);
    }

    private async Task EnviarAsync(Cita cita, Uri url, MailAddress remitente, CancellationToken ct)
    {
        var config = opciones.Value;
        // El enlace dirige al detalle de la reserva; el cliente debe iniciar sesión para consultarlo.
        var detalle = $"{url.AbsoluteUri.TrimEnd('/')}/Reservas/Detalle/{cita.CitaId}";
        // Busca el idioma configurado por usuario y usa el predeterminado si no está disponible.
        var preferencia = configuracion[$"IdiomasNotificaciones:Destinatarios:{cita.Cliente.UsuarioId}"];
        var idioma = Idiomas.Disponibles.FirstOrDefault(opcion => opcion.Codigo == preferencia).Codigo
            ?? Idiomas.Predeterminado;
        var cultura = CultureInfo.GetCultureInfo(idioma);
        string asunto;
        string cuerpo;
        var idiomaAnterior = CultureInfo.CurrentUICulture;
        try
        {
            // Selecciona los recursos del destinatario y aplica su cultura a la fecha y las horas.
            CultureInfo.CurrentUICulture = cultura;
            asunto = textos["WashLabs · Recordatorio de reserva #{0}", cita.CitaId];
            var servicio = contenido is null ? textos[cita.Servicio.Nombre].Value
                : await contenido.MostrarAsync("Servicio", cita.ServicioId, "Nombre", cita.Servicio.Nombre, nombreComercial: true);
            cuerpo = textos["Correo.Recordatorio.Cuerpo",
                cita.Cliente.NombreCompleto, cita.Fecha.ToString("d", cultura), cita.HoraInicio.ToString("HH:mm", cultura),
                cita.HoraFin.ToString("HH:mm", cultura), cita.Sucursal.Nombre, servicio, detalle];
        }
        finally
        {
            // Restaura la cultura incluso si falla la generación del mensaje.
            CultureInfo.CurrentUICulture = idiomaAnterior;
        }
        // Libera el mensaje y el cliente SMTP al terminar el intento de entrega.
        using var mensaje = new MailMessage(remitente, new MailAddress(cita.Cliente.Correo))
        {
            Subject = asunto,
            Body = cuerpo
        };
        using var smtp = new SmtpClient(config.ServidorSmtp, config.PuertoSmtp);
        if (!string.IsNullOrWhiteSpace(config.CarpetaDemostracion))
        {
            // Genera archivos de correo para revisar la demostración sin conectarse a un servidor.
            smtp.DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory;
            smtp.PickupDirectoryLocation = Directory.CreateDirectory(config.CarpetaDemostracion).FullName;
        }
        else
        {
            // La entrega real se autentica con el remitente y la clave configurados.
            smtp.EnableSsl = true;
            smtp.Credentials = new NetworkCredential(remitente.Address, config.ClaveSmtp);
        }
        // Interrumpe la entrega al detener la aplicación o al superar los 30 segundos.
        using var plazo = CancellationTokenSource.CreateLinkedTokenSource(ct);
        plazo.CancelAfter(TimeSpan.FromSeconds(30));
        await smtp.SendMailAsync(mensaje, plazo.Token);
    }
}
