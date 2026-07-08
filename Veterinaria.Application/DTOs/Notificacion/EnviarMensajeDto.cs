namespace Veterinaria.Application.DTOs.Notificacion;

public class EnviarMensajeDto
{
    public int VeterinarioId { get; set; }
    public string Mensaje { get; set; } = string.Empty;
    public string TipoConsulta { get; set; } = string.Empty;
}
