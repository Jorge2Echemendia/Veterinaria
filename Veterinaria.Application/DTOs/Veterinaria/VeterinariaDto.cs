using System.ComponentModel.DataAnnotations;
namespace Veterinaria.Application.DTOs.Veterinaria;

public class VeterinariaDtos
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Especificar la especialidad es obligatoria")]
    [StringLength(25, ErrorMessage = "La especialidad no puede exceder los 25 caracteres")]
    public string Especialidad { get; set; } = string.Empty;

    [Required]
    public bool Activo { get; set; } = true;

    [Required]
    public int UserId { get; set; }

    public string? VeterinarioNombre { get; set; }
}