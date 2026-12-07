using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using WashLabs.Models.DTOs;
namespace WashLabs.ViewModels;
public sealed class RegistroVehiculoViewModel
{
    public const string OpcionOtraMarca = "__otra__";
    public static IReadOnlyList<string> Marcas { get; } = Array.AsReadOnly(new[]
    {
        "Audi", "BMW", "BYD", "Changan", "Chery", "Chevrolet", "Dongfeng", "Ford", "GAC",
        "Geely", "Great Wall", "Haval", "Honda", "Hyundai", "Isuzu", "JAC", "Jeep", "Jetour",
        "Kia", "Land Rover", "Lexus", "Mazda", "Mercedes-Benz", "MG", "Mitsubishi", "Nissan",
        "Peugeot", "Renault", "Subaru", "Suzuki", "Tesla", "Toyota", "Volkswagen"
    });

    public string? SeleccionMarca { get; set; }
    public string? OtraMarca { get; set; }
    public RegistroVehiculoDTO Vehiculo { get; set; } = new();
    [ValidateNever] public IReadOnlyList<ClienteOpcionDTO> Clientes { get; set; } = [];
}
