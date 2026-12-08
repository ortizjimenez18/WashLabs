using WashLabs.Models.DTOs;
namespace WashLabs.ViewModels;
public sealed record GraficoDashboardViewModel(string Id, string Titulo, string Tipo,
    IReadOnlyList<DatoDashboard> Datos, string Unidad, bool Horizontal = false, bool Estados = false);
