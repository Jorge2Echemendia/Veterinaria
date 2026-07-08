using Veterinaria.Application.DTOs.Vacuna;

namespace Veterinaria.Client.Interface;

public interface IVacunaServiceApi
{
    Task<List<VacunaDto>> GetByMascotaIdAsync(int mascotaId);
    Task<VacunaDto?> CreateAsync(CrearVacunaDto dto);
    Task<bool> DeleteAsync(int id);
}
