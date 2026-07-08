namespace Veterinaria.Application.DTOs.Cita;

public class CitaDto
{
    public int Id { get; set; }
    public int MascotaId { get; set; }
    public int VeterinarioId { get; set; }
    public int ClienteId { get; set; }
    public DateTime FechaSolicitada { get; set; }
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFin { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public string Estado { get; set; } = "Pendiente";
    public string? NotasVeterinario { get; set; }
    public DateTime FechaCreacion { get; set; }
    public string? MascotaNombre { get; set; }
    public string? VeterinarioNombre { get; set; }
    public string? ClienteNombre { get; set; }
}

public class SolicitarCitaDto
{
    public int MascotaId { get; set; }
    public int VeterinarioId { get; set; }
    public int ClienteId { get; set; }
    public DateTime FechaSolicitada { get; set; }
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFin { get; set; }
    public string Motivo { get; set; } = string.Empty;
}
