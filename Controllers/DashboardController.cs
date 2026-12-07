using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WashLabs.Models;
using WashLabs.Services.Implementations;

namespace WashLabs.Controllers;

[Authorize(Roles = "Administrador,Encargado")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class DashboardController(DashboardService dashboard) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct) =>
        await dashboard.ObtenerAsync(User.Id(), ct) is { } datos ? View(datos) : Forbid();
}
