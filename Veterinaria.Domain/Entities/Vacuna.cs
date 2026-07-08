namespace Veterinaria.Domain.Entities;

public class Vacuna
{
    public int Id { get; set; }
    public int MascotaId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public DateTime FechaAplicacion { get; set; }
    public DateTime? FechaProxima { get; set; }
    public string? Lote { get; set; }
    public string? Veterinario { get; set; }

    public Mascota? Mascota { get; set; }
}
