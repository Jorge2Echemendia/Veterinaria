using Veterinaria.Domain.Enums;

namespace Veterinaria.Application.DTOs.Notificacion;

public class NotificacionDto
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string Mensaje { get; set; } = string.Empty;
    public int ReferenciaId { get; set; }
    public bool Leida { get; set; }
    public DateTime FechaCreacion { get; set; }
}
