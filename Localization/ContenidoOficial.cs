using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Localization;
using WashLabs.Data.Context;

namespace WashLabs.Localization;

public sealed class ContenidoOficial(WashLabsDbContext db, IStringLocalizer<Textos> textos, ILogger<ContenidoOficial> logger)
{
    private static readonly HashSet<string> NombresComerciales = new(StringComparer.Ordinal)
    {
        "Wash Express", "Wash Complete", "Interior Deep Clean", "Kit WashLabs Custom Care"
    };
    private readonly Dictionary<string, Task<Dictionary<(string Tipo, int Id, string Campo), string>>> cargas = new();

    public async Task<string> MostrarAsync(string tipo, int id, string campo, string original, bool nombreComercial = false)
    {
        var idioma = CultureInfo.CurrentUICulture.Name;
        if (idioma == Idiomas.Predeterminado || string.IsNullOrWhiteSpace(original)) return original;
        if (nombreComercial && NombresComerciales.Contains(original)) return original;

        if (!cargas.TryGetValue(idioma, out var carga))
            cargas[idioma] = carga = CargarAsync(idioma);
        var traducciones = await carga;
        if (traducciones.TryGetValue((tipo, id, campo), out var valor)) return valor;
        var recurso = textos[original];
        if (!recurso.ResourceNotFound) return recurso.Value;

        logger.LogWarning("Traducción oficial faltante: {Tipo}/{Id}/{Campo}/{Idioma}", tipo, id, campo, idioma);
        return original;
    }

    public string LineaHistorica(string descripcion)
    {
        var completa = textos[descripcion];
        if (!completa.ResourceNotFound) return completa.Value;
        var partes = descripcion.Split(": ", 2, StringSplitOptions.None);
        return partes.Length == 2 ? $"{textos[partes[0]]}: {textos[partes[1]]}" : descripcion;
    }

    private async Task<Dictionary<(string, int, string), string>> CargarAsync(string idioma)
    {
        var traducciones = new Dictionary<(string, int, string), string>();
        var conexion = db.Database.GetDbConnection();
        await db.Database.OpenConnectionAsync();
        try
        {
            await using var comando = conexion.CreateCommand();
            comando.Transaction = db.Database.CurrentTransaction?.GetDbTransaction();
            comando.CommandText = """
                IF OBJECT_ID(N'dbo.TraduccionesContenido', N'U') IS NOT NULL
                    EXEC sys.sp_executesql
                        N'SELECT Tipo, RegistroId, Campo, Texto FROM dbo.TraduccionesContenido WHERE Cultura = @Idioma',
                        N'@Idioma varchar(5)', @Idioma = @cultura;
                """;
            var parametro = comando.CreateParameter();
            parametro.ParameterName = "@cultura";
            parametro.Value = idioma;
            comando.Parameters.Add(parametro);
            await using var lector = await comando.ExecuteReaderAsync();
            while (await lector.ReadAsync())
                traducciones[(lector.GetString(0), lector.GetInt32(1), lector.GetString(2))] = lector.GetString(3);
        }
        finally
        {
            await db.Database.CloseConnectionAsync();
        }
        return traducciones;
    }
}
