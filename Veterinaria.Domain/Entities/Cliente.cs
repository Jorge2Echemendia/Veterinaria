using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Veterinaria.Domain.Entities;

public class Cliente
{
    [Key] // Esto define que Id es la clave primaria
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Autogenerado
    public int Id { get; set; }
    [Required]

    public int UserId { get; set; }
    public ICollection<Mascota> Mascotas { get; set; } = new List<Mascota>();

    public User? User { get; set; }
}