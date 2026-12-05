using System.ComponentModel.DataAnnotations;

namespace Veterinaria.Application.DTOs.Auth;

public class RegisterDto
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

    public string Telefono { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
}