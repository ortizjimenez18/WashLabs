using System.Diagnostics;
using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WashLabs.Data.Context;
using WashLabs.Data.Entities;

internal static class PruebasHttpAutenticadas
{
    public static async Task EjecutarAsync()
    {
        var cadena = Environment.GetEnvironmentVariable("WASHLABS_TEST_CONNECTION")
            ?? throw new InvalidOperationException("Configura la conexión aislada WASHLABS_TEST_CONNECTION.");
        if (new SqlConnectionStringBuilder(cadena).InitialCatalog != "WashLabs_Pruebas_Avance3")
            throw new InvalidOperationException("Las sesiones de prueba solo usan WashLabs_Pruebas_Avance3.");
        await using var db = new WashLabsDbContext(new DbContextOptionsBuilder<WashLabsDbContext>().UseSqlServer(cadena).Options);
        var usuarios = await db.Usuarios.Include(u => u.Rol).Where(u => u.Activo).ToListAsync();
        var directorio = await db.Usuarios.AsNoTracking().Include(u => u.Rol).ToListAsync();
        if (usuarios.Count != 3 || usuarios.Any(u => u.Correo != u.Rol.Nombre.ToLowerInvariant() + "@example.invalid"))
            throw new InvalidOperationException("Solo se admiten las tres cuentas sintéticas creadas por el preparador.");
        var clave = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(24));
        foreach (var usuario in usuarios) usuario.PasswordHash = new PasswordHasher<Usuario>().HashPassword(usuario, clave);
        await db.SaveChangesAsync();
        // La clave aleatoria permanece en memoria; no se imprime ni se guarda en archivos.
        var inicio = new ProcessStartInfo("dotnet") { UseShellExecute = false, CreateNoWindow = true,
            RedirectStandardOutput = true, RedirectStandardError = true, WorkingDirectory = Directory.GetCurrentDirectory() };
        inicio.ArgumentList.Add(Path.GetFullPath(Environment.GetEnvironmentVariable("WASHLABS_TEST_APP_PATH") ?? "bin/Debug/net8.0/WashLabs.dll"));
        inicio.ArgumentList.Add("--urls"); inicio.ArgumentList.Add("http://127.0.0.1:5291");
        inicio.Environment["ASPNETCORE_ENVIRONMENT"] = "Development";
        inicio.Environment["ConnectionStrings__WashLabsDB"] = cadena;
        inicio.Environment["Recordatorios__Habilitado"] = "false";
        var sinHacienda = Environment.GetEnvironmentVariable("WASHLABS_TEST_HACIENDA_OFFLINE") == "1";
        if (sinHacienda)
        {
            inicio.Environment["HTTPS_PROXY"] = "http://127.0.0.1:1";
            inicio.Environment["NO_PROXY"] = "localhost,127.0.0.1";
        }
        using var proceso = Process.Start(inicio) ?? throw new InvalidOperationException("No se pudo iniciar WashLabs.");
        var salida = proceso.StandardOutput.ReadToEndAsync();
        var errores = proceso.StandardError.ReadToEndAsync();
        var total = 0;
        long? reservaHttp = null;
        long? proformaHttp = null;
        void Verificar(bool condicion, string nombre)
        {
            if (!condicion) throw new InvalidOperationException("FALLÓ: " + nombre);
            total++;
            Console.WriteLine("APROBADA: " + nombre);
        }
        try
        {
            using var comprobacion = new HttpClient { BaseAddress = new Uri("http://127.0.0.1:5291"), Timeout = TimeSpan.FromSeconds(2) };
            var disponible = false;
            for (var intento = 0; intento < 40 && !disponible; intento++)
            {
                if (proceso.HasExited) throw new InvalidOperationException("El servidor de pruebas terminó antes de iniciar.");
                try { using var respuesta = await comprobacion.GetAsync("/Cuenta/Entrar"); disponible = respuesta.StatusCode == HttpStatusCode.OK; }
                catch (HttpRequestException) { }
                catch (TaskCanceledException) { }
                if (!disponible) await Task.Delay(500);
            }
            Verificar(disponible, "Servidor HTTP sobre base aislada");
            if (Environment.GetEnvironmentVariable("WASHLABS_I18N_VISUAL_TESTS") == "1")
                await PruebasSelectorIdioma.EjecutarAsync(comprobacion.BaseAddress!, Verificar);
            using (var anonimo = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false }) { BaseAddress = comprobacion.BaseAddress })
            {
                foreach (var ruta in new[] { "/Usuarios", "/Usuarios/Detalle/1" })
                {
                    using var respuesta = await anonimo.GetAsync(ruta);
                    Verificar(respuesta.StatusCode == HttpStatusCode.Redirect && respuesta.Headers.Location!.ToString().Contains("/Cuenta/Entrar"), "Usuarios: anónimo requiere sesión " + ruta);
                }
            }
            static string Token(string html)
            {
                var token = Regex.Match(html, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"");
                if (!token.Success) throw new InvalidOperationException("No se encontró el token antifalsificación.");
                return WebUtility.HtmlDecode(token.Groups[1].Value);
            }
            foreach (var usuario in usuarios.OrderBy(u => u.Rol.Nombre == "Cliente" ? 0 : u.Rol.Nombre == "Encargado" ? 1 : 2))
            {
                using var handler = new HttpClientHandler { AllowAutoRedirect = false, CookieContainer = new CookieContainer() };
                using var cliente = new HttpClient(handler) { BaseAddress = comprobacion.BaseAddress };
                var entrada = await cliente.GetStringAsync("/Cuenta/Entrar");
                using var acceso = await cliente.PostAsync("/Cuenta/Entrar", new FormUrlEncodedContent(new Dictionary<string, string> {
                    ["Correo"] = usuario.Correo, ["Clave"] = clave, ["__RequestVerificationToken"] = Token(entrada) }));
                Verificar(acceso.StatusCode == HttpStatusCode.Redirect && handler.CookieContainer.GetCookies(cliente.BaseAddress!).Cast<Cookie>()
                    .Any(c => c.Name == "WashLabs.Session"), $"Login y cookie del rol {usuario.Rol.Nombre}");
                const string retornoIdioma = "/Reservas?origen=i18n";
                var pantalla = await cliente.GetStringAsync(retornoIdioma);
                foreach (var idioma in new[] { "en-US", "fr-FR", "es-CR" })
                {
                    using var cambio = await cliente.PostAsync("/Idioma/Cambiar", new FormUrlEncodedContent(new Dictionary<string, string>
                    {
                        ["idioma"] = idioma,
                        ["retorno"] = retornoIdioma,
                        ["__RequestVerificationToken"] = Token(pantalla)
                    }));
                    Verificar(cambio.StatusCode == HttpStatusCode.Redirect && cambio.Headers.Location?.OriginalString == retornoIdioma,
                        $"{usuario.Rol.Nombre}: retorno al cambiar a {idioma}");
                    pantalla = await cliente.GetStringAsync(retornoIdioma);
                    Verificar(pantalla.Contains($"<html lang=\"{idioma}\">") && pantalla.Contains("/Cuenta/Salir"),
                        $"{usuario.Rol.Nombre}: conserva la sesión en {idioma}");
                }
                foreach (var ruta in new[] { "/Usuarios", "/Usuarios/Detalle/" + usuarios[0].UsuarioId })
                {
                    using var respuesta = await cliente.GetAsync(ruta);
                    var esAdmin = usuario.Rol.Nombre == "Administrador";
                    Verificar(esAdmin ? respuesta.StatusCode == HttpStatusCode.OK : respuesta.StatusCode == HttpStatusCode.Redirect
                        && respuesta.Headers.Location!.ToString().Contains("/Cuenta/SinPermiso"), $"{usuario.Rol.Nombre}: permisos de {ruta}");
                    if (esAdmin)
                    {
                        var contenido = WebUtility.HtmlDecode(await respuesta.Content.ReadAsStringAsync());
                        Verificar(!contenido.Contains("PasswordHash") && usuarios.All(u => !contenido.Contains(u.PasswordHash)), "HTML no expone hashes");
                        if (ruta == "/Usuarios")
                        {
                            Verificar(contenido.Contains("<h1>Lista de Usuarios</h1>")
                                && Regex.Matches(contenido, "data-user-id=").Count == directorio.Count, "Título exacto y todos los usuarios visibles en Razor (incluye inactivos)");
                            foreach (var registro in directorio)
                            {
                                var fila = Regex.Match(contenido, $"<tr data-user-id=\"{registro.UsuarioId}\">(.*?)</tr>", RegexOptions.Singleline).Value;
                                Verificar(fila.Contains(registro.NombreCompleto) && fila.Contains(registro.Rol.Nombre)
                                    && fila.Contains(registro.Correo) && fila.Contains(registro.Activo ? ">Activo<" : ">Inactivo<")
                                    && fila.Contains("/Usuarios/Detalle/" + registro.UsuarioId), "Fila muestra datos y enlace reales: " + registro.UsuarioId);
                            }
                        }
                        else Verificar(contenido.Contains("Volver al listado") && contenido.Contains(usuarios[0].Correo), "Detalle muestra cuenta y regreso al listado");
                    }
                }
                if (usuario.Rol.Nombre == "Administrador")
                {
                    using var inexistente = await cliente.GetAsync("/Usuarios/Detalle/" + int.MaxValue);
                    Verificar(inexistente.StatusCode == HttpStatusCode.NotFound, "Usuario inexistente devuelve HTTP 404");
                    if (Environment.GetEnvironmentVariable("WASHLABS_VISUAL_TESTS") == "1")
                        await PruebasNavegadorUsuarios.EjecutarAsync(cliente.BaseAddress!, usuario.Correo, clave, usuarios[0].UsuarioId, Verificar);
                }
                foreach (var ruta in new[] { "/Reservas", "/Facturacion", "/Vehiculos", "/WashPoints" })
                {
                    using var respuesta = await cliente.GetAsync(ruta);
                    Verificar(respuesta.StatusCode == HttpStatusCode.OK, $"{usuario.Rol.Nombre}: {ruta} accesible");
                }
                using var mantenimiento = await cliente.GetAsync("/Productos/Mantenimiento");
                Verificar(usuario.Rol.Nombre == "Cliente" ? mantenimiento.StatusCode == HttpStatusCode.Redirect
                    && mantenimiento.Headers.Location!.ToString().Contains("/Cuenta/SinPermiso") : mantenimiento.StatusCode == HttpStatusCode.OK,
                    $"{usuario.Rol.Nombre}: autorización de mantenimiento");
                var html = await cliente.GetStringAsync("/Reservas");
                Verificar(html.Contains("/Usuarios") == (usuario.Rol.Nombre == "Administrador"), "Menú Usuarios respeta rol " + usuario.Rol.Nombre);
                var documento = await db.Facturas.AsNoTracking().Where(f => f.CitaId.HasValue && (usuario.Rol.Nombre == "Administrador"
                    || usuario.Rol.Nombre == "Cliente" && f.ClienteId == usuario.UsuarioId
                    || usuario.Rol.Nombre == "Encargado" && f.SucursalId == usuario.SucursalId))
                    .OrderByDescending(f => f.FacturaId).FirstAsync();
                var detalleDocumento = await cliente.GetStringAsync("/Facturacion/Detalle/" + documento.FacturaId);
                Verificar(detalleDocumento.Contains(documento.TipoDocumento) && detalleDocumento.Contains("IVA"),
                    $"{usuario.Rol.Nombre}: detalle Razor con tipo e IVA");
                Verificar(detalleDocumento.Contains("billing-logo") && detalleDocumento.Contains("Imprimir") && detalleDocumento.Contains("Identificaci"),
                    $"{usuario.Rol.Nombre}: encabezado comercial e impresión disponibles");
                var filtrado = await cliente.GetStringAsync($"/Facturacion?NumeroDocumento={documento.FacturaId}&TipoDocumento={documento.TipoDocumento}&EstadoFacturaId={documento.EstadoFacturaId}&Orden=mayor");
                Verificar(Regex.Matches(filtrado, "data-document-id=").Count == 1 && filtrado.Contains($"data-document-id=\"{documento.FacturaId}\""),
                    $"{usuario.Rol.Nombre}: filtros GET combinados localizan el documento");
                var cabecera = Regex.Match(filtrado, "<thead>(.*?)</thead>", RegexOptions.Singleline).Value;
                Verificar(Regex.Matches(cabecera, "<th ").Count == 4, "Historial conserva cuatro campos principales");
                var sinDocumentos = await cliente.GetStringAsync("/Facturacion?NumeroDocumento=" + long.MaxValue);
                Verificar(sinDocumentos.Contains("No encontramos documentos") && sinDocumentos.Contains("Limpiar filtros"), "Sin resultados ofrece limpiar filtros");
                var fechasInvalidas = await cliente.GetStringAsync("/Facturacion?FechaInicial=2030-01-01&FechaFinal=2020-01-01");
                Verificar(WebUtility.HtmlDecode(fechasInvalidas).Contains("La fecha inicial no puede ser posterior"), "HTTP valida rango de fechas");
                var detalleReserva = await cliente.GetStringAsync("/Reservas/Detalle/" + documento.CitaId);
                Verificar(detalleReserva.Contains("/Facturacion/Detalle/" + documento.FacturaId),
                    $"{usuario.Rol.Nombre}: reserva enlaza su documento");
                if (usuario.Rol.Nombre == "Cliente")
                {
                    using var completar = await cliente.PostAsync("/Reservas/Completar/" + documento.CitaId,
                        new FormUrlEncodedContent(new Dictionary<string, string> { ["__RequestVerificationToken"] = Token(detalleReserva) }));
                    Verificar(completar.StatusCode == HttpStatusCode.Redirect && completar.Headers.Location!.ToString().Contains("/Cuenta/SinPermiso"),
                        "HTTP: cliente no puede completar citas");
                    using var agregar = await cliente.PostAsync("/Facturacion/AgregarProducto/" + documento.FacturaId,
                        new FormUrlEncodedContent(new Dictionary<string, string> { ["__RequestVerificationToken"] = Token(detalleReserva), ["productoId"] = "1", ["cantidad"] = "1" }));
                    Verificar(agregar.StatusCode == HttpStatusCode.Redirect && agregar.Headers.Location!.ToString().Contains("/Cuenta/SinPermiso"),
                        "HTTP: cliente no puede agregar productos");
                    using var editar = await cliente.PostAsync("/Facturacion/CambiarCantidad/" + documento.FacturaId,
                        new FormUrlEncodedContent(new Dictionary<string, string> { ["__RequestVerificationToken"] = Token(detalleReserva), ["detalleId"] = "1", ["cantidad"] = "2" }));
                    Verificar(editar.StatusCode == HttpStatusCode.Redirect && editar.Headers.Location!.ToString().Contains("/Cuenta/SinPermiso"), "HTTP: cliente no cambia cantidades");
                    using var quitar = await cliente.PostAsync("/Facturacion/QuitarProducto/" + documento.FacturaId,
                        new FormUrlEncodedContent(new Dictionary<string, string> { ["__RequestVerificationToken"] = Token(detalleReserva), ["detalleId"] = "1" }));
                    Verificar(quitar.StatusCode == HttpStatusCode.Redirect && quitar.Headers.Location!.ToString().Contains("/Cuenta/SinPermiso"), "HTTP: cliente no quita productos");
                    var servicio = await db.SucursalServicios.AsNoTracking().Where(s => s.Servicio.Nombre.StartsWith("TST integración "))
                        .OrderByDescending(s => s.ServicioId).FirstAsync();
                    var referencia = await db.Citas.AsNoTracking().Where(c => c.ServicioId == servicio.ServicioId && c.SucursalId == servicio.SucursalId)
                        .OrderBy(c => c.Fecha).FirstAsync();
                    var reservas = new WashLabs.Services.Implementations.ReservaService(new WashLabs.Data.Repositories.ReservaRepository(db));
                    var fecha = referencia.Fecha.AddDays(10);
                    while (fecha <= referencia.Fecha.AddDays(20)
                        && !(await reservas.HorariosAsync(usuario.UsuarioId, servicio.ServicioId, fecha, default, servicio.SucursalId)).Contains(new TimeOnly(9, 0)))
                        fecha = fecha.AddDays(1);
                    var formulario = await cliente.GetStringAsync($"/Reservas/Crear?sucursalId={servicio.SucursalId}&servicioId={servicio.ServicioId}");
                    var campos = new Dictionary<string, string> { ["__RequestVerificationToken"] = Token(formulario),
                        ["Reserva.SucursalId"] = servicio.SucursalId.ToString(), ["Reserva.ClienteId"] = usuario.UsuarioId.ToString(),
                        ["Reserva.VehiculoId"] = referencia.VehiculoId.ToString(), ["Reserva.ServicioId"] = servicio.ServicioId.ToString(),
                        ["Reserva.Fecha"] = fecha.ToString("yyyy-MM-dd"), ["Reserva.HoraInicio"] = "09:00", ["Reserva.Observaciones"] = "TST HTTP integración" };
                    var preguntas = await db.PreguntasReserva.Where(p => p.Activa).OrderBy(p => p.Orden).ToListAsync();
                    for (var i = 0; i < preguntas.Count; i++)
                    {
                        campos[$"Reserva.Respuestas[{i}].PreguntaId"] = preguntas[i].PreguntaReservaId.ToString();
                        campos[$"Reserva.Respuestas[{i}].Respuesta"] = "Prueba HTTP";
                    }
                    using var crear = await cliente.PostAsync("/Reservas/Crear", new FormUrlEncodedContent(campos));
                    Verificar(crear.StatusCode == HttpStatusCode.Redirect && crear.Headers.Location!.ToString().Contains("/Reservas/Detalle/"),
                        "HTTP: cliente crea reserva con formulario MVC");
                    var idCreado = long.Parse(crear.Headers.Location!.OriginalString.Split('/')[^1]);
                    reservaHttp = await db.Citas.Where(c => c.CitaId == idCreado && c.VehiculoId == referencia.VehiculoId
                        && c.Fecha == fecha && c.HoraInicio == new TimeOnly(9, 0))
                        .Select(c => c.CitaId).SingleAsync();
                    proformaHttp = await db.Facturas.Where(f => f.CitaId == reservaHttp && f.TipoDocumento == "PROFORMA").Select(f => f.FacturaId).SingleAsync();
                    Verificar(proformaHttp.HasValue && await db.DetallesFactura.CountAsync(d => d.FacturaId == proformaHttp && d.ServicioId == servicio.ServicioId) == 1,
                        "HTTP: reserva persiste proforma con su servicio");
                    using var repetir = await cliente.PostAsync("/Reservas/Crear", new FormUrlEncodedContent(campos));
                    Verificar(repetir.StatusCode == HttpStatusCode.Redirect && await db.Facturas.CountAsync(f => f.CitaId == reservaHttp) == 1,
                        "HTTP: doble envío no duplica proforma");
                    var detallePropio = await cliente.GetStringAsync(crear.Headers.Location!.ToString());
                    Verificar(detallePropio.Contains("Confirmar cita"), "HTTP: el cliente ve la acción de confirmar en el detalle");
                    var confirmarUrl = "/Reservas/Confirmar/" + reservaHttp;
                    var confirmarFormulario = new Dictionary<string, string> { ["__RequestVerificationToken"] = Token(detallePropio) };
                    using var confirmar = await cliente.PostAsync(confirmarUrl, new FormUrlEncodedContent(confirmarFormulario));
                    using var confirmarOtraVez = await cliente.PostAsync(confirmarUrl, new FormUrlEncodedContent(confirmarFormulario));
                    Verificar(confirmar.StatusCode == HttpStatusCode.Redirect && confirmarOtraVez.StatusCode == HttpStatusCode.Redirect &&
                        await db.Citas.AnyAsync(c => c.CitaId == reservaHttp && c.EstadoCita.Nombre == "Confirmada"),
                        "HTTP: la confirmación del cliente persiste y admite reintento");
                }
                if (usuario.Rol.Nombre == "Encargado")
                {
                    var referencia = await db.Citas.AsNoTracking().SingleAsync(c => c.CitaId == reservaHttp);
                    var formulario = await cliente.GetStringAsync($"/Reservas/Crear?servicioId={referencia.ServicioId}");
                    var servicioReservas = new WashLabs.Services.Implementations.ReservaService(new WashLabs.Data.Repositories.ReservaRepository(db));
                    var hora = (await servicioReservas.HorariosAsync(usuario.UsuarioId, referencia.ServicioId, referencia.Fecha, default, referencia.SucursalId))
                        .First(h => h > referencia.HoraFin);
                    var campos = new Dictionary<string, string> { ["__RequestVerificationToken"] = Token(formulario),
                        ["Reserva.SucursalId"] = referencia.SucursalId.ToString(), ["Reserva.ClienteId"] = referencia.ClienteId.ToString(),
                        ["Reserva.VehiculoId"] = referencia.VehiculoId.ToString(), ["Reserva.ServicioId"] = referencia.ServicioId.ToString(),
                        ["Reserva.Fecha"] = referencia.Fecha.ToString("yyyy-MM-dd"), ["Reserva.HoraInicio"] = hora.ToString("HH:mm") };
                    var preguntas = await db.PreguntasReserva.Where(p => p.Activa).OrderBy(p => p.Orden).ToListAsync();
                    for (var i = 0; i < preguntas.Count; i++)
                    {
                        campos[$"Reserva.Respuestas[{i}].PreguntaId"] = preguntas[i].PreguntaReservaId.ToString();
                        campos[$"Reserva.Respuestas[{i}].Respuesta"] = "Prueba encargado";
                    }
                    using var crear = await cliente.PostAsync("/Reservas/Crear", new FormUrlEncodedContent(campos));
                    Verificar(html.Contains("/Reservas/Crear") && crear.StatusCode == HttpStatusCode.Redirect
                        && crear.Headers.Location!.ToString().Contains("/Reservas/Detalle/"), "HTTP: encargado crea reserva desde su historial");
                    var idCreado = long.Parse(crear.Headers.Location!.OriginalString.Split('/')[^1]);
                    reservaHttp = await db.Citas.Where(c => c.CitaId == idCreado && c.VehiculoId == referencia.VehiculoId
                        && c.Fecha == referencia.Fecha && c.HoraInicio == hora)
                        .Select(c => c.CitaId).SingleAsync();
                    proformaHttp = await db.Facturas.Where(f => f.CitaId == reservaHttp).Select(f => f.FacturaId).SingleAsync();
                    var reservaCreada = WebUtility.HtmlDecode(await cliente.GetStringAsync(crear.Headers.Location!.ToString()));
                    Verificar(reservaCreada.Contains("Reserva registrada correctamente") &&
                        reservaCreada.Contains("Prueba encargado") && reservaCreada.Contains("/Facturacion/Detalle/" + proformaHttp),
                        "HTTP: detalle confirma la reserva, muestra respuestas y enlaza a la proforma");
                    var proformaHtml = await cliente.GetStringAsync("/Facturacion/Detalle/" + proformaHttp);
                    Verificar(proformaHtml.Contains("Agregar producto"), "HTTP: encargado dispone del formulario de productos");
                    var productos = await db.Productos.AsNoTracking().Where(p => p.Nombre.StartsWith("TST producto ")).OrderByDescending(p => p.ProductoId).Take(2).ToListAsync();
                    var catalogoHtml = await cliente.GetStringAsync($"/Facturacion/Detalle/{proformaHttp}?mostrarProductos=true");
                    Verificar(productos.All(p => catalogoHtml.Contains($"value=\"{p.ProductoId}\" data-price=\""))
                        && !catalogoHtml.Contains("id=\"busquedaProducto\""),
                        "HTTP: selección directa ofrece productos con precio sin búsqueda previa");
                    foreach (var producto in productos)
                    {
                        using var incluir = await cliente.PostAsync("/Facturacion/AgregarProducto/" + proformaHttp,
                            new FormUrlEncodedContent(new Dictionary<string, string> { ["__RequestVerificationToken"] = Token(proformaHtml),
                                ["productoId"] = producto.ProductoId.ToString(), ["cantidad"] = "1" }));
                        Verificar(incluir.StatusCode == HttpStatusCode.Redirect, "HTTP: producto agregado por encargado");
                    }
                    var lineaEditable = await db.DetallesFactura.AsNoTracking().SingleAsync(d => d.FacturaId == proformaHttp && d.ProductoId == productos[0].ProductoId);
                    var lineaQuitable = await db.DetallesFactura.AsNoTracking().SingleAsync(d => d.FacturaId == proformaHttp && d.ProductoId == productos[1].ProductoId);
                    var volverUrl = "/Facturacion?NumeroDocumento=" + proformaHttp;
                    using var cambiar = await cliente.PostAsync("/Facturacion/CambiarCantidad/" + proformaHttp,
                        new FormUrlEncodedContent(new Dictionary<string, string> { ["__RequestVerificationToken"] = Token(proformaHtml),
                            ["detalleId"] = lineaEditable.DetalleFacturaId.ToString(), ["cantidad"] = "3", ["volverUrl"] = volverUrl }));
                    Verificar(cambiar.StatusCode == HttpStatusCode.Redirect
                        && await db.DetallesFactura.AnyAsync(d => d.DetalleFacturaId == lineaEditable.DetalleFacturaId && d.Cantidad == 3), "HTTP: cambiar cantidad persiste en SQL");
                    var actualizadaHtml = await cliente.GetStringAsync(cambiar.Headers.Location!.ToString());
                    Verificar(WebUtility.HtmlDecode(actualizadaHtml).Contains("Cantidad actualizada") && actualizadaHtml.Contains("href=\"/Facturacion?NumeroDocumento="),
                        "HTTP: proforma se actualiza y conserva retorno al historial filtrado");
                    using var retirar = await cliente.PostAsync("/Facturacion/QuitarProducto/" + proformaHttp,
                        new FormUrlEncodedContent(new Dictionary<string, string> { ["__RequestVerificationToken"] = Token(proformaHtml), ["detalleId"] = lineaQuitable.DetalleFacturaId.ToString() }));
                    Verificar(retirar.StatusCode == HttpStatusCode.Redirect && !await db.DetallesFactura.AnyAsync(d => d.DetalleFacturaId == lineaQuitable.DetalleFacturaId)
                        && await db.DetallesFactura.CountAsync(d => d.FacturaId == proformaHttp) == 2, "HTTP: quitar producto conserva servicio y actualiza orden");
                    using var restaurar = await cliente.PostAsync("/Facturacion/AgregarProducto/" + proformaHttp,
                        new FormUrlEncodedContent(new Dictionary<string, string> { ["__RequestVerificationToken"] = Token(proformaHtml), ["productoId"] = productos[1].ProductoId.ToString(), ["cantidad"] = "1" }));
                    Verificar(restaurar.StatusCode == HttpStatusCode.Redirect && await db.DetallesFactura.CountAsync(d => d.FacturaId == proformaHttp) == 3, "HTTP: varios productos pertenecen al mismo documento");
                    if (Environment.GetEnvironmentVariable("WASHLABS_VISUAL_TESTS") == "1")
                        await PruebasNavegadorFacturacion.EjecutarAsync(cliente.BaseAddress!, usuario.Correo, clave, proformaHttp!.Value, Verificar);
                    var reservaHtml = await cliente.GetStringAsync("/Reservas/Detalle/" + reservaHttp);
                    var proformaFinal = WebUtility.HtmlDecode(await cliente.GetStringAsync("/Facturacion/Detalle/" + proformaHttp));
                    var cotizacion = Regex.Match(proformaFinal, "name=\"cotizacion\" value=\"([^\"]+)\"").Groups[1].Value;
                    Verificar(cotizacion.Length > 0 && (sinHacienda ? proformaFinal.Contains("Equivalente en dólares no disponible")
                        : proformaFinal.Contains("Tipo de cambio de venta · Hacienda")), "HTTP: la proforma refleja disponibilidad real de Hacienda");
                    using var finalizar = await cliente.PostAsync("/Facturacion/CompletarCita/" + proformaHttp,
                        new FormUrlEncodedContent(new Dictionary<string, string> { ["__RequestVerificationToken"] = Token(reservaHtml), ["cotizacion"] = cotizacion }));
                    Verificar(finalizar.StatusCode == HttpStatusCode.Redirect
                        && await db.Facturas.AnyAsync(f => f.FacturaId == proformaHttp && f.TipoDocumento == "FACTURA" && f.EstadoFactura.Nombre == "Pendiente")
                        && await db.DetallesFactura.CountAsync(d => d.FacturaId == proformaHttp) == 3
                        && await db.MovimientosWashPoints.CountAsync(m => m.CitaId == reservaHttp && m.TipoMovimiento == "ACUMULA") == 1,
                        "HTTP: completar conserva tres líneas, emite factura y acredita lavado");
                    var emitida = await db.Facturas.AsNoTracking().Include(f => f.DetallesFactura).SingleAsync(f => f.FacturaId == proformaHttp);
                    var finalHtml = WebUtility.HtmlDecode(await cliente.GetStringAsync("/Facturacion/Detalle/" + proformaHttp));
                    Verificar(emitida.Total == emitida.DetallesFactura.Sum(l => (l.Subtotal ?? 0) + (l.Impuesto ?? 0))
                        && emitida.Impuesto == emitida.DetallesFactura.Sum(l => l.Impuesto ?? 0), "HTTP: importes e IVA de la factura coinciden con SQL");
                    if (Environment.GetEnvironmentVariable("WASHLABS_I18N_VISUAL_TESTS") == "1")
                        await PruebasSelectorIdioma.VerificarFacturaAsync(cliente.BaseAddress!, emitida.FacturaId,
                            handler.CookieContainer.GetCookies(cliente.BaseAddress!)["WashLabs.Session"]!.Value, Verificar);
                    Verificar(sinHacienda ? emitida.TipoCambioVenta is null && emitida.FechaTipoCambioVenta is null &&
                            finalHtml.Contains("Equivalente en dólares no disponible")
                        : emitida.TipoCambioVenta is > 0 && emitida.FechaTipoCambioVenta.HasValue &&
                            finalHtml.Contains("USD " + new WashLabs.Models.DTOs.TipoCambioVentaDTO(emitida.TipoCambioVenta.Value,
                                emitida.FechaTipoCambioVenta.Value).Equivalente(emitida.Total).ToString("N2", System.Globalization.CultureInfo.GetCultureInfo("es-CR"))),
                        "HTTP: reabrir conserva el equivalente emitido o la ausencia de tasa");
                    var vehiculo = await db.Citas.AsNoTracking().Where(c => c.CitaId == reservaHttp).Select(c => c.Vehiculo).SingleAsync();
                    var ficha = WebUtility.HtmlDecode(await cliente.GetStringAsync("/Vehiculos/Detalle/" + vehiculo.VehiculoId));
                    Verificar(ficha.Contains("loyalty-card-header") && ficha.Contains(vehiculo.Matricula) && ficha.Contains("Editar vehículo"), "HTTP: vehículo previo muestra ficha WashPoints y acción de editar");
                    var historialEncargado = await cliente.GetStringAsync("/Reservas?cliente=" + Uri.EscapeDataString(usuarios.Single(u => u.UsuarioId == emitida.ClienteId).NombreCompleto)
                        + "&fecha=" + (await db.Citas.Where(c => c.CitaId == reservaHttp).Select(c => c.Fecha).SingleAsync()).ToString("yyyy-MM-dd"));
                    Verificar(historialEncargado.Contains("/Reservas/Detalle/" + reservaHttp), "HTTP: el encargado localiza la cita con ambos filtros");
                    using var repetir = await cliente.PostAsync("/Reservas/Completar/" + reservaHttp,
                        new FormUrlEncodedContent(new Dictionary<string, string> { ["__RequestVerificationToken"] = Token(reservaHtml) }));
                    Verificar(repetir.StatusCode == HttpStatusCode.Redirect
                        && await db.MovimientosWashPoints.CountAsync(m => m.CitaId == reservaHttp && m.TipoMovimiento == "ACUMULA") == 1,
                        "HTTP: doble finalización mantiene un lavado");

                    var nueva = await cliente.GetStringAsync("/Facturacion/Crear");
                    var solicitud = Regex.Match(nueva, "name=\"Solicitud.SolicitudId\"[^>]*value=\"([^\"]+)\"").Groups[1].Value;
                    var tarifa = await db.Citas.AsNoTracking().Where(c => c.CitaId == reservaHttp).Select(c => c.ServicioId).SingleAsync();
                    var emision = new Dictionary<string, string> { ["__RequestVerificationToken"] = Token(nueva),
                        ["Solicitud.SolicitudId"] = solicitud, ["Solicitud.SucursalId"] = usuario.SucursalId!.Value.ToString(),
                        ["Solicitud.ClienteId"] = emitida.ClienteId.ToString(),
                        ["Solicitud.Lineas[0].Articulo"] = $"P:{productos[0].ProductoId}", ["Solicitud.Lineas[0].Cantidad"] = "2",
                        ["Solicitud.Lineas[1].Articulo"] = $"S:{tarifa}", ["Solicitud.Lineas[1].Cantidad"] = "1" };
                    using var directa = await cliente.PostAsync("/Facturacion/Crear", new FormUrlEncodedContent(emision));
                    using var directaRepetida = await cliente.PostAsync("/Facturacion/Crear", new FormUrlEncodedContent(emision));
                    Verificar(directa.StatusCode == HttpStatusCode.Redirect && directa.Headers.Location == directaRepetida.Headers.Location
                        && Guid.TryParse(solicitud, out _), "HTTP: factura independiente mixta y reenvío redirigen al mismo documento");
                    var solicitudId = Guid.Parse(solicitud);
                    var venta = await db.Facturas.AsNoTracking().Include(f => f.DetallesFactura).SingleAsync(f => f.SolicitudEmisionId == solicitudId);
                    Verificar(venta.CitaId is null && venta.SucursalId == usuario.SucursalId && venta.DetallesFactura.Count == 2 &&
                        venta.Total == venta.DetallesFactura.Sum(l => (l.Subtotal ?? 0) + (l.Impuesto ?? 0)), "SQL: venta directa conserva las líneas y los importes calculados");
                }
                using var sinToken = await cliente.PostAsync("/Cuenta/Salir", new FormUrlEncodedContent(new Dictionary<string, string>()));
                Verificar(sinToken.StatusCode == HttpStatusCode.BadRequest, "Logout sin token rechazado");
                using var salir = await cliente.PostAsync("/Cuenta/Salir", new FormUrlEncodedContent(new Dictionary<string, string> {
                    ["__RequestVerificationToken"] = Token(html) }));
                Verificar(salir.StatusCode == HttpStatusCode.Redirect, $"{usuario.Rol.Nombre}: cierre de sesión");
                using var privado = await cliente.GetAsync("/Reservas");
                Verificar(privado.StatusCode == HttpStatusCode.Redirect && privado.Headers.Location!.ToString().Contains("/Cuenta/Entrar"),
                    "Ruta privada exige autenticación después de salir");
            }
            Console.WriteLine($"Total: {total} verificaciones HTTP autenticadas. Reserva, factura y productos de prueba conservados en la base aislada; hashes de tres cuentas sintéticas renovados.");
        }
        finally
        {
            if (!proceso.HasExited) proceso.Kill(entireProcessTree: true);
            await proceso.WaitForExitAsync();
            await Task.WhenAll(salida, errores);
        }
    }
}
