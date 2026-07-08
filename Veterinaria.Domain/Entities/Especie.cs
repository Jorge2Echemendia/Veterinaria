using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Veterinaria.Domain.Entities;

public class Especie
{
    [Key] // Esto define que Id es la clave primaria
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Autogenerado
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public ICollection<Mascota>? Mascotas { get; set; }
}