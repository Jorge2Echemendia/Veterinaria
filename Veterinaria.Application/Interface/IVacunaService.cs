using Veterinaria.Application.DTOs.Vacuna;

namespace Veterinaria.Application.Interface;

public interface IVacunaService
{
    Task<IEnumerable<VacunaDto>> GetByMascotaIdAsync(int mascotaId);
    Task<VacunaDto> CreateAsync(CrearVacunaDto dto);
    Task DeleteAsync(int id);
}
