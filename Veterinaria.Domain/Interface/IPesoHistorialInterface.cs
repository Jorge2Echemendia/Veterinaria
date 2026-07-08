using Veterinaria.Domain.Entities;

namespace Veterinaria.Domain.Interface;

public interface IPesoHistorialInterface
{
    Task<PesoHistorial?> GetByIdAsync(int id);
    Task<IEnumerable<PesoHistorial>> GetByMascotaIdAsync(int mascotaId);
    Task AddAsync(PesoHistorial peso);
    Task DeleteAsync(int id);
}
