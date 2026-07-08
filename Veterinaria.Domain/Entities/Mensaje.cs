using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Veterinaria.Domain.Entities;

public class Mensaje
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public int RemitenteId { get; set; }
    public int DestinatarioId { get; set; }
    public int VeterinarioId { get; set; }
    public string TipoConsulta { get; set; } = string.Empty;
    public string MensajeTexto { get; set; } = string.Empty;
    public string? Respuesta { get; set; }
    public DateTime FechaEnvio { get; set; } = DateTime.UtcNow;
    public DateTime? FechaRespuesta { get; set; }
    public bool Respondido { get; set; }

    public User? Remitente { get; set; }
    public User? Destinatario { get; set; }
}
