using Veterinaria.Application.DTOs.PesoHistorial;

namespace Veterinaria.Application.Interface;

public interface IPesoHistorialService
{
    Task<IEnumerable<PesoHistorialDto>> GetByMascotaIdAsync(int mascotaId);
    Task<PesoHistorialDto> CreateAsync(CrearPesoDto dto);
    Task DeleteAsync(int id);
}
