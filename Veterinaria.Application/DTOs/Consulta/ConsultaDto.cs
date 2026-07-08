using System.ComponentModel.DataAnnotations;

namespace Veterinaria.Application.DTOs.Consulta;

public class ConsultaDto
{
    public int Id { get; set; }
    
    [Required]
    public DateTime Fecha { get; set; }
    
    [Required]
    [StringLength(500)]
    public string Motivo { get; set; } = string.Empty;
    
    public string Diagnostico { get; set; } = string.Empty;
    public string Observaciones { get; set; } = string.Empty;
    public string Tratamiento { get; set; } = string.Empty;
    
    [Range(0, 100000)]
    public decimal Precio { get; set; }
    
    public int MascotaId { get; set; }
    public int VeterinarioId { get; set; }
    public int TipoConsultaId { get; set; }
    public string Estado { get; set; } = "Completada";
    public int? CitaId { get; set; }

    // Propiedades de solo lectura para mostrar información
    public string? MascotaNombre { get; set; }
    public string? VeterinarioNombre { get; set; }
    public string? TipoConsultaNombre { get; set; }
    public string? ClienteNombre { get; set; }
}