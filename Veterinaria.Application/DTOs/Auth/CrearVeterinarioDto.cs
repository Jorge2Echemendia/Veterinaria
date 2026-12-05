using System.ComponentModel.DataAnnotations;

namespace Veterinaria.Application.DTOs.Auth;

public class CrearVeterinarioDto
{
    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(100)]
    public string Apellido { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;

    [Phone]
    public string Telefono { get; set; } = string.Empty;

    [Required]
    [StringLength(25)]
    public string Especialidad { get; set; } = string.Empty;
}
