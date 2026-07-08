namespace Veterinaria.Application.DTOs.Mensaje;

public class MensajeDto
{
    public int Id { get; set; }
    public int RemitenteId { get; set; }
    public int DestinatarioId { get; set; }
    public int VeterinarioId { get; set; }
    public string TipoConsulta { get; set; } = string.Empty;
    public string MensajeTexto { get; set; } = string.Empty;
    public string? Respuesta { get; set; }
    public DateTime FechaEnvio { get; set; }
    public DateTime? FechaRespuesta { get; set; }
    public bool Respondido { get; set; }
    public string RemitenteNombre { get; set; } = string.Empty;
    public string DestinatarioNombre { get; set; } = string.Empty;
}

public class EnviarMensajeRequest
{
    public int VeterinarioId { get; set; }
    public int DestinatarioId { get; set; }
    public string TipoConsulta { get; set; } = string.Empty;
    public string MensajeTexto { get; set; } = string.Empty;
}

public class ResponderMensajeRequest
{
    public string Respuesta { get; set; } = string.Empty;
}
