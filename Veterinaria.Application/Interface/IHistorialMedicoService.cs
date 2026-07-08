using Veterinaria.Application.DTOs.HistorialMedico;

namespace Veterinaria.Application.Interface;

public interface IHistorialMedicoService
{
    Task<IEnumerable<HistorialMedicoDto>> GetByMascotaAsync(int mascotaId);
    Task<HistorialMedicoDto> AddAsync(int mascotaId, string tipo, string descripcion, string archivoUrl);
    Task DeleteAsync(int id);
}
