using Microsoft.EntityFrameworkCore;
using WashLabs.Data.Context;
using WashLabs.Data.Entities;

namespace WashLabs.Data.Repositories;

// Consulta las reservas elegibles y persiste el resultado de cada intento de notificación.
public sealed class RecordatorioRepository(WashLabsDbContext db)
{
    // Solo incluye reservas de la fecha indicada, sin notificar, con cliente y sucursal activos.
    // Los estados cancelados o finalizados quedan excluidos del envío.
    private IQueryable<Cita> Pendientes(DateOnly fecha) => db.Citas.Where(c =>
        c.Fecha == fecha && !c.Notificado && c.Cliente.Activo && c.Sucursal.Activa &&
        (c.EstadoCita.Nombre == "Pendiente" || c.EstadoCita.Nombre == "Confirmada" || c.EstadoCita.Nombre == "Reprogramada"));

    // Obtiene los identificadores por hora de inicio; los detalles se cargan al procesar cada cita.
    public Task<List<long>> CitasPorNotificarAsync(DateOnly fecha, CancellationToken ct) =>
        Pendientes(fecha).OrderBy(c => c.HoraInicio).Select(c => c.CitaId).ToListAsync(ct);

    // Devuelve false si la cita dejó de ser elegible y true si la entrega y el commit finalizaron.
    // El delegado permite que el servicio de aplicación se encargue de la entrega del correo.
    public async Task<bool> NotificarAsync(long id, DateOnly fecha, DateTime ahora, Func<Cita, CancellationToken, Task> enviar, CancellationToken ct)
    {
        // Mantiene la actualización y la entrega dentro del mismo intento transaccional.
        await using var transaccion = await db.Database.BeginTransactionAsync(ct);
        // El UPDATE toma el bloqueo antes del envío. Si SMTP falla, la transacción revierte la marca.
        // Reevalúa los filtros para coordinar ejecuciones concurrentes sobre la misma reserva.
        var reservada = await Pendientes(fecha).Where(c => c.CitaId == id).ExecuteUpdateAsync(
            s => s.SetProperty(c => c.Notificado, true).SetProperty(c => c.FechaNotificacion, ahora), ct);
        // Si otro proceso ya notificó la cita o cambió su elegibilidad, no se envía otro correo.
        if (reservada != 1) return false;

        // Carga los datos del destinatario y de la reserva sin seguimiento de cambios de EF.
        var cita = await db.Citas.AsNoTracking().Include(c => c.Cliente).Include(c => c.Sucursal)
            .Include(c => c.Servicio).SingleAsync(c => c.CitaId == id, ct);
        await enviar(cita, ct);
        // Tras la entrega, intenta confirmar la marca aunque se haya solicitado detener el servicio.
        // SMTP es externo a la transacción: si el commit falla, un reintento podría duplicar el correo.
        await transaccion.CommitAsync(CancellationToken.None);
        return true;
    }
}
