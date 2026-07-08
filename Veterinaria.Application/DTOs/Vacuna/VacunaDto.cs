namespace Veterinaria.Application.DTOs.Vacuna;

public class VacunaDto
{
    public int Id { get; set; }
    public int MascotaId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public DateTime FechaAplicacion { get; set; }
    public DateTime? FechaProxima { get; set; }
    public string? Lote { get; set; }
    public string? Veterinario { get; set; }
}

public class CrearVacunaDto
{
    public int MascotaId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public DateTime FechaAplicacion { get; set; }
    public DateTime? FechaProxima { get; set; }
    public string? Lote { get; set; }
    public string? Veterinario { get; set; }
}
