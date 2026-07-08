using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Veterinaria.Domain.Entities;

public class HistorialMedico
{
    [Key] // Esto define que Id es la clave primaria
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Autogenerado
    public int Id { get; set; }
    public int MascotaId { get; set; }
    public DateTime Fecha { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string ArchivoUrl { get; set; } = string.Empty;

    public Mascota? Mascota { get; set; }
}