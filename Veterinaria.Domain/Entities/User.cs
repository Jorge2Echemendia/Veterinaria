

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Veterinaria.Domain.Entities;

public class User
{
    [Key] // Esto define que Id es la clave primaria
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Autogenerado
    public int Id { get; set; }
    [Required]
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;

    public string Rol { get; set; } = string.Empty;

    public DateTime FechaRegistro { get; set; }

    public Cliente? Cliente { get; set; }
    public Veterinario? Veterinario { get; set; }
}