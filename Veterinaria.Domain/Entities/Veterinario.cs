using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Veterinaria.Domain.Entities;

public class Veterinario
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public string Especialidad { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;

    public int UserId { get; set; }
    public User ? User { get; set; }

    public ICollection<Consulta>? Consultas { get; set; }

}