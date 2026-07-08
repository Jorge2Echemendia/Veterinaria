namespace Veterinaria.Application.DTOs.HistorialMedico;

public class HistorialMedicoDto
{
    public int Id { get; set; }
    public int MascotaId { get; set; }
    public DateTime Fecha { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string ArchivoUrl { get; set; } = string.Empty;
    public string MascotaNombre { get; set; } = string.Empty;
    public bool EsImagen => ArchivoUrl?.Contains(".jpg") == true ||
                            ArchivoUrl?.Contains(".jpeg") == true ||
                            ArchivoUrl?.Contains(".png") == true ||
                            ArchivoUrl?.Contains(".gif") == true ||
                            ArchivoUrl?.Contains(".webp") == true;
}
