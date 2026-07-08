using Veterinaria.Application.DTOs.PesoHistorial;

namespace Veterinaria.Client.Interface;

public interface IPesoServiceApi
{
    Task<List<PesoHistorialDto>> GetByMascotaIdAsync(int mascotaId);
    Task<PesoHistorialDto?> CreateAsync(CrearPesoDto dto);
    Task<bool> DeleteAsync(int id);
}
