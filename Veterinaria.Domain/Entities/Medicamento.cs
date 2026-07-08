namespace Veterinaria.Domain.Entities;

public class Medicamento
{
    public int Id { get; set; }
    public int ConsultaId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Dosis { get; set; } = string.Empty;
    public string Frecuencia { get; set; } = string.Empty;
    public string Duracion { get; set; } = string.Empty;
    public string? Instrucciones { get; set; }

    public Consulta? Consulta { get; set; }
}
