namespace Veterinaria.Domain.Entities;

public class PesoHistorial
{
    public int Id { get; set; }
    public int MascotaId { get; set; }
    public float Peso { get; set; }
    public DateTime Fecha { get; set; }
    public string? Notas { get; set; }

    public Mascota? Mascota { get; set; }
}
