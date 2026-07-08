using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Veterinaria.Domain.Entities;

public class Consulta
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public string Diagnostico { get; set; } = string.Empty;
    public string Observaciones { get; set; } = string.Empty;
    public string Tratamiento { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int MascotaId { get; set; }
    public int VeterinarioId { get; set; }
    public int TipoConsultaId { get; set; }
    public string Estado { get; set; } = "Completada";
    public int? CitaId { get; set; }

    public Mascota? Mascota { get; set; }
    public Veterinario? Veterinario { get; set; }
    public TipoConsulta? TipoConsulta { get; set; }
    public Cita? Cita { get; set; }
    public ICollection<Medicamento>? Medicamentos { get; set; }
}
