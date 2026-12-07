using Microsoft.EntityFrameworkCore;
using WashLabs.Data.Context;
using WashLabs.Data.Entities;

namespace WashLabs.Data.Repositories;

internal static class VentasConsulta
{
    public static IQueryable<DetalleFactura> Lineas(WashLabsDbContext context) =>
        context.DetallesFactura.AsNoTracking().Where(l =>
            l.Factura.TipoDocumento == "FACTURA" && l.Factura.EstadoFactura.Nombre != "Anulada");
}
