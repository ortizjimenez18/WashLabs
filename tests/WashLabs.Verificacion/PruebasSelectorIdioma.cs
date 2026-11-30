using System.Text.Json;

internal static class PruebasSelectorIdioma
{
    public static async Task VerificarFacturaAsync(Uri servidor, long facturaId, string sesion, Action<bool, string> verificar)
    {
        var carpeta = Path.GetFullPath("artifacts/i18n/navegador");
        Directory.CreateDirectory(carpeta);
        await using var navegador = new NavegadorCatalogo();
        await navegador.IniciarAsync(CrearPerfil());
        await navegador.ComandoAsync("Network.setCookie", new { name = "WashLabs.Session", value = sesion, url = servidor.AbsoluteUri });
        var ruta = new Uri(servidor, $"/Facturacion/Detalle/{facturaId}").AbsoluteUri;
        await navegador.ComandoAsync("Page.navigate", new { url = ruta });
        await EsperarAsync(navegador, "document.readyState === 'complete' && !!document.querySelector('.billing-invoice')");
        var totalInicial = await navegador.EvaluarAsync("document.querySelector('.billing-grand-total dd').textContent.trim()");

        foreach (var (idioma, etiqueta) in new[] { ("en-US", "Bill to"), ("fr-FR", "Facturé à"), ("es-CR", "Facturado a") })
        {
            await navegador.ComandoAsync("Emulation.setEmulatedMedia", new { media = "screen" });
            await navegador.EvaluarAsync($"document.querySelector('.nav-idioma button[value={idioma}]').click(); true");
            await EsperarAsync(navegador, $"document.readyState === 'complete' && document.documentElement.lang === {JsonSerializer.Serialize(idioma)}");
            await navegador.ComandoAsync("Emulation.setEmulatedMedia", new { media = "print" });
            var datos = await navegador.EvaluarAsync("""
                ({
                    etiqueta: document.querySelector('.billing-invoice-meta h3').textContent.trim(),
                    total: document.querySelector('.billing-grand-total dd').textContent.trim(),
                    imprimible: document.querySelector('.billing-grand-total').getClientRects().length > 0
                        && document.querySelector('.site-header').getClientRects().length === 0
                })
                """);
            verificar(datos.GetProperty("etiqueta").GetString() == etiqueta
                && datos.GetProperty("total").GetString() == totalInicial.GetString()
                && datos.GetProperty("imprimible").GetBoolean(), $"Factura imprimible y mismo total en CRC en {idioma}");
            var resultado = await navegador.ComandoAsync("Page.printToPDF", new { printBackground = true, preferCSSPageSize = true });
            var pdf = Convert.FromBase64String(resultado.GetProperty("data").GetString()!);
            verificar(pdf.AsSpan().StartsWith("%PDF-"u8), $"PDF generado en {idioma}");
            await File.WriteAllBytesAsync(Path.Combine(carpeta, $"factura-prueba-{idioma}.pdf"), pdf);
        }
    }

    public static async Task EjecutarAsync(Uri servidor, Action<bool, string> verificar)
    {
        var carpeta = Path.GetFullPath("artifacts/i18n/navegador");
        Directory.CreateDirectory(carpeta);
        await using var navegador = new NavegadorCatalogo();
        await navegador.IniciarAsync(CrearPerfil());

        const string ruta = "/Home/Privacy?origen=i18n";
        foreach (var ancho in new[] { 1366, 1024, 390 })
        {
            await navegador.ComandoAsync("Emulation.setDeviceMetricsOverride",
                new { width = ancho, height = 850, deviceScaleFactor = 1, mobile = ancho == 390 });
            await navegador.ComandoAsync("Page.navigate", new { url = new Uri(servidor, ruta).ToString() });
            await EsperarAsync(navegador, "document.readyState === 'complete' && !!document.querySelector('.nav-idioma')");

            foreach (var idioma in new[] { "en-US", "fr-FR", "es-CR" })
            {
                const string abrir = """
                    (() => {
                        const menu = document.querySelector('.menu-toggle');
                        if (menu.offsetWidth && menu.getAttribute('aria-expanded') === 'false') menu.click();
                        const selector = document.querySelector('.nav-idioma');
                        if (!selector.open) selector.querySelector('summary').click();
                        return [...selector.querySelectorAll('button')].every(button => {
                            const rect = button.getBoundingClientRect();
                            return rect.width > 0 && rect.left >= 0 && rect.right <= innerWidth + 1;
                        }) && document.documentElement.scrollWidth <= innerWidth + 1;
                    })()
                    """;
                verificar((await navegador.EvaluarAsync(abrir)).GetBoolean(), $"Selector visible sin desbordamiento a {ancho}px");
                var anterior = (await navegador.EvaluarAsync("document.documentElement.lang")).GetString();
                const string banderas = """
                    [...document.querySelectorAll('.nav-idioma .bandera')].filter(
                        bandera => getComputedStyle(bandera).backgroundImage !== 'none'
                    ).length === 3
                    """;
                verificar((await navegador.EvaluarAsync(banderas)).GetBoolean(), $"Tres banderas visibles en {anterior} a {ancho}px");
                var captura = await navegador.ComandoAsync("Page.captureScreenshot", new { format = "png" });
                await File.WriteAllBytesAsync(Path.Combine(carpeta, $"selector-{ancho}-{anterior}.png"),
                    Convert.FromBase64String(captura.GetProperty("data").GetString()!));
                await navegador.EvaluarAsync(
                    $"document.querySelector('.nav-idioma button[value={idioma}]').click(); true");
                await EsperarAsync(navegador, $"document.readyState === 'complete' && document.documentElement.lang === {JsonSerializer.Serialize(idioma)}");
                verificar((await navegador.EvaluarAsync($"location.pathname + location.search === {JsonSerializer.Serialize(ruta)}")).GetBoolean(),
                    $"Selector conserva la pantalla en {idioma} a {ancho}px");
            }
        }
    }

    private static string CrearPerfil()
    {
        var perfil = Path.GetFullPath(Path.Combine("obj", "i18n-navegador", Guid.NewGuid().ToString("N")));
        Directory.CreateDirectory(perfil);
        return perfil;
    }

    private static async Task EsperarAsync(NavegadorCatalogo navegador, string condicion)
    {
        for (var intento = 0; intento < 50; intento++)
        {
            if ((await navegador.EvaluarAsync(condicion)).GetBoolean())
            {
                return;
            }
            await Task.Delay(100);
        }
        throw new InvalidOperationException("El navegador no mostró el estado esperado del selector.");
    }
}
