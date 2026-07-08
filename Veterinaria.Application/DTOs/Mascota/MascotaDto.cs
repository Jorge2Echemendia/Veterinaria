using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Veterinaria.Application.DTOs.Mascota;

public class MascotaDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(100)]
    public string Raza { get; set; } = string.Empty;

    [Required]
    [RegularExpression("^[MF]$", ErrorMessage = "El sexo debe ser 'M' o 'F'")]
    public string Sexo { get; set; } = string.Empty;

    public int Edad { get; set; }

    [Required]
    [Range(0.1, 200, ErrorMessage = "El peso debe estar entre 0.1 y 200 kg")]
    public float Peso { get; set; }

    [Required]
    public int ClienteId { get; set; }

    [Required]
    public int EspecieId { get; set; }

    // Propiedades de solo LECTURA (se llenan automáticamente)
    public string EspecieNombre { get; set; } = string.Empty;
    public string ClienteNombre { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }
}