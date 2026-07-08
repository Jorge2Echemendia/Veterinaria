using Veterinaria.Application.DTOs.HistorialMedico;

namespace Veterinaria.Client.Interface;

public interface IHistorialMedicoServiceApi
{
    Task<List<HistorialMedicoDto>> GetByMascotaAsync(int mascotaId);
    Task<HistorialMedicoDto?> UploadAsync(int mascotaId, Stream fileStream, string fileName, string? descripcion);
    Task<byte[]?> ExportarPdfAsync(int mascotaId);
    Task<bool> DeleteAsync(int id);
}
