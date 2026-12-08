using WashLabs.Services.DependencyInjection;
using WashLabs.Services.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.Extensions.Localization;
using WashLabs.Localization;

var configurarAcceso = args.Contains("--configurar-acceso");
// Proyecto académico: licencia Community de QuestPDF.
QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
var builder = WebApplication.CreateBuilder(args.Where(a => a != "--configurar-acceso").ToArray());
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true)
    .AddEnvironmentVariables()
    .AddCommandLine(args.Where(a => a != "--configurar-acceso").ToArray());

// i18n: registra los localizadores y busca las traducciones en la carpeta Resources.
// IStringLocalizer<Textos> utiliza Resources/Localization.Textos.<cultura>.resx.
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
builder.Services.AddScoped<ContenidoOficial>();
builder.Services.AddScoped<WashLabs.Services.DocumentosPdf>();
// Centraliza los idiomas admitidos y la lectura de la preferencia desde la cookie.
builder.Services.Configure<RequestLocalizationOptions>(Idiomas.Configurar);

builder.Services.AddControllersWithViews(options =>
{
    // Traduce los errores de ModelState antes de presentar una vista.
    options.Filters.Add<FiltroMensajes>();
    // Admite los decimales enviados por formularios HTML con independencia del idioma visual.
    options.ModelBinderProviders.Insert(0, new DecimalFormularioProvider());
}).AddViewLocalization() // Habilita recursos propios de cada vista, como los de Privacy.
    .AddDataAnnotationsLocalization(options =>
    {
        // Las validaciones de los modelos comparten el mismo recurso de traducciones.
        options.DataAnnotationLocalizerProvider = (_, factory) => factory.Create(typeof(Textos));
    });
builder.Services.AddOptions<Microsoft.AspNetCore.Mvc.MvcOptions>()
    .Configure<IStringLocalizer<Textos>>((options, textos) =>
    {
        // Localiza las etiquetas de los campos y los mensajes de conversión de datos de MVC.
        options.ModelMetadataDetailsProviders.Add(new NombresDeCampos(textos));
        options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor((_, campo) =>
            textos["El valor ingresado en {0} no es válido.", campo]);
        options.ModelBindingMessageProvider.SetValueMustNotBeNullAccessor(_ => textos["Este campo es obligatorio."]);
        options.ModelBindingMessageProvider.SetValueMustBeANumberAccessor(campo => textos["Ingrese un número válido en {0}.", campo]);
        options.ModelBindingMessageProvider.SetUnknownValueIsInvalidAccessor(campo => textos["El valor ingresado en {0} no es válido.", campo]);
    });
/* Sistema recordatorios  */
// Registra los servicios de las capas de la aplicación y sus dependencias de datos.
builder.Services.AddWashLabsServices(builder.Configuration);
// Enlaza horarios, remitente y medio de entrega con la sección Recordatorios de configuración.
builder.Services.AddOptions<WashLabs.Services.RecordatoriosOpciones>()
    .BindConfiguration("Recordatorios");
// Cada ámbito de ejecución obtiene su repositorio y servicio de envío.
builder.Services.AddScoped<WashLabs.Data.Repositories.RecordatorioRepository>();
builder.Services.AddScoped<WashLabs.Services.EnviarRecordatorios>();
// El host mantiene el programador en segundo plano durante la vida de la aplicación.
builder.Services.AddHostedService<WashLabs.Services.ProgramadorRecordatorios>();
/* Fin sistema recordatorios  */

builder.Services.AddMemoryCache();
builder.Services.AddHttpClient(nameof(WashLabs.Services.TipoCambioHacienda), cliente =>
{
    cliente.BaseAddress = new Uri("https://api.hacienda.go.cr/");
    cliente.Timeout = TimeSpan.FromSeconds(3);
});
builder.Services.AddScoped<WashLabs.Services.TipoCambioHacienda>();
builder.Services.AddScoped<WashLabs.Services.IImagenService, WashLabs.Services.ImagenService>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.LoginPath = "/Cuenta/Entrar";
    options.AccessDeniedPath = "/Cuenta/SinPermiso";
    options.Cookie.Name = "WashLabs.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment() ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
    options.Events.OnValidatePrincipal = async context =>
    {
        var id = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
        var usuario = int.TryParse(id, out var usuarioId) ? await context.HttpContext.RequestServices
            .GetRequiredService<ICuentaService>().SesionAsync(usuarioId, context.HttpContext.RequestAborted) : null;
        if (usuario is null || usuario.VersionAcceso != context.Principal?.FindFirstValue("VersionAcceso")
            || usuario.Rol != context.Principal?.FindFirstValue(ClaimTypes.Role)
            || (usuario.SucursalId?.ToString() ?? "") != context.Principal?.FindFirstValue("SucursalId"))
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync();
        }
    };
});
builder.Services.AddRateLimiter(options =>
{
    options.AddPolicy("acceso", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "local", _ => new FixedWindowRateLimiterOptions {
            PermitLimit = 5, Window = TimeSpan.FromMinutes(1), QueueLimit = 0, AutoReplenishment = true }));
    options.OnRejected = async (context, ct) => {
        context.HttpContext.Response.StatusCode = 429;
        var textos = context.HttpContext.RequestServices.GetRequiredService<IStringLocalizer<Textos>>();
        await context.HttpContext.Response.WriteAsync(textos["Demasiados intentos. Espera un minuto y vuelve a intentar."], ct);
    };
});

var app = builder.Build();
if (configurarAcceso)
{
    using var scope = app.Services.CreateScope();
    Console.Write("Correo de un usuario activo existente: ");
    var correo = Console.ReadLine() ?? "";
    static string LeerClave(string texto)
    {
        Console.Write(texto);
        var clave = new System.Text.StringBuilder();
        while (true)
        {
            var tecla = Console.ReadKey(true);
            if (tecla.Key == ConsoleKey.Enter) { Console.WriteLine(); return clave.ToString(); }
            if (tecla.Key == ConsoleKey.Backspace && clave.Length > 0) { clave.Length--; Console.Write("\b \b"); }
            else if (!char.IsControl(tecla.KeyChar) && clave.Length < 128) { clave.Append(tecla.KeyChar); Console.Write('*'); }
        }
    }
    var clave = LeerClave("Nueva contraseña (12–128 caracteres): ");
    var confirmacion = LeerClave("Repite la contraseña: ");
    var guardada = clave == confirmacion && await scope.ServiceProvider.GetRequiredService<ICuentaService>().ConfigurarClaveLocalAsync(correo, clave);
    Console.WriteLine(guardada ? "Acceso configurado." : "No se pudo configurar. Revisa el usuario y la contraseña.");
    Environment.ExitCode = guardada ? 0 : 1;
    return;
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
// Lee la cookie de idioma en cada solicitud y establece CurrentCulture y CurrentUICulture
// antes de ejecutar las vistas y los demás componentes que generan mensajes traducidos.
app.UseRequestLocalization();
app.UseStatusCodePagesWithReExecute("/Home/NoEncontrado", "?codigo={0}");
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
