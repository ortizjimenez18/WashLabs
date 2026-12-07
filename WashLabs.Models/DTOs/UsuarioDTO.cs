using System.ComponentModel.DataAnnotations;

namespace WashLabs.Models.DTOs;

// Contrato de lectura: nunca contiene credenciales ni datos de sesión.
public sealed record UsuarioDTO(int UsuarioId, string NombreCompleto, string Rol,
    string Correo, bool Activo, string Telefono, DateTime FechaRegistro,
    int? SucursalId = null, string? Sucursal = null);

public sealed class EditarUsuarioDTO
{
    [Required, StringLength(150)]
    public string Nombre { get; set; } = "";

    [Required, StringLength(25)]
    public string Telefono { get; set; } = "";
}
