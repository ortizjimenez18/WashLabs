using Cronos;
using Microsoft.Extensions.Options;

namespace WashLabs.Services;

// Ejecuta los recordatorios en segundo plano mientras la aplicación está activa.
public sealed class ProgramadorRecordatorios(IServiceScopeFactory scopes, IOptions<RecordatoriosOpciones> opciones,
    ILogger<ProgramadorRecordatorios> logger) : BackgroundService
{
    // El host inicia este método y solicita su cancelación cuando se detiene la aplicación.
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        // La configuración permite activar o desactivar el envío automático.
        var config = opciones.Value;
        if (!config.Habilitado) return;

        // Cron define el horario de ejecución usando la hora de Costa Rica.
        var cron = CronExpression.Parse(config.Cron);
        var zona = TimeZoneInfo.FindSystemTimeZoneById("Central America Standard Time");
        while (!ct.IsCancellationRequested)
        {
            // Calcula la próxima ejecución y espera hasta ese momento; ct permite detener la espera.
            var ahora = DateTimeOffset.UtcNow;
            var siguiente = cron.GetNextOccurrence(ahora, zona);
            // Termina si la expresión no tiene otra fecha de ejecución futura.
            if (siguiente is null) return;
            logger.LogInformation("Siguiente ejecución de recordatorios: {Fecha}", TimeZoneInfo.ConvertTime(siguiente.Value, zona));
            await Task.Delay(siguiente.Value - ahora, ct);
            try
            {
                // Crea un ámbito por ciclo y delega el envío de recordatorios para las reservas de mañana.
                // El ámbito proporciona un DbContext propio y lo libera al finalizar el ciclo.
                await using var scope = scopes.CreateAsyncScope();
                await scope.ServiceProvider.GetRequiredService<EnviarRecordatorios>().EjecutarAsync(ct);
            }
            catch (Exception ex) when (!ct.IsCancellationRequested)
            {
                // Registra el error y permite continuar con la siguiente ejecución programada.
                logger.LogError(ex, "Falló el ciclo de recordatorios.");
            }
        }
    }
}
