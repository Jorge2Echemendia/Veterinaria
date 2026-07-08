namespace Veterinaria.Application.DTOs.PesoHistorial;

public class PesoHistorialDto
{
    public int Id { get; set; }
    public int MascotaId { get; set; }
    public float Peso { get; set; }
    public DateTime Fecha { get; set; }
    public string? Notas { get; set; }
}

public class CrearPesoDto
{
    public int MascotaId { get; set; }
    public float Peso { get; set; }
    public DateTime? Fecha { get; set; }
    public string? Notas { get; set; }
}
