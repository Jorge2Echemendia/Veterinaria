using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Veterinaria.Domain.Entities;

public class TipoConsulta
{
    [Key] // Esto define que Id es la clave primaria
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)] public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty; // Vacunación, Cirugía, etc.
    public ICollection<Consulta>? Consultas { get; set; }
}