namespace WashLabs.Models.DTOs;

public static class CanjeWashPoints
{
    public const string Servicio = "Wash Express";
    public const string Concepto = "Canje WashPoints";
    public const int Meta = 10;
    public const decimal Limite = 10000m;

    public static decimal TotalLinea(decimal neto, decimal impuesto) =>
        decimal.Round(neto, 2, MidpointRounding.AwayFromZero)
        + decimal.Round(neto * impuesto / 100m, 2, MidpointRounding.AwayFromZero);

    public static decimal NetoConDescuento(decimal bruto, decimal impuesto, decimal saldoBeneficio)
    {
        var objetivo = Math.Max(0m, TotalLinea(bruto, impuesto) - saldoBeneficio);
        var inferior = 0m;
        var superior = bruto * 100m;
        while (inferior < superior)
        {
            var medio = decimal.Floor((inferior + superior) / 2m);
            if (TotalLinea(medio / 100m, impuesto) < objetivo) inferior = medio + 1m;
            else superior = medio;
        }
        return inferior / 100m;
    }

    public static bool EsWashExpress(string nombre) =>
        string.Equals(nombre.Trim(), Servicio, StringComparison.OrdinalIgnoreCase);
}

public sealed record PremioWashPoints(string Codigo, string Nombre, string Tipo, decimal Valor, int? SucursalId = null)
{
    public string? Sucursal { get; init; }
}
