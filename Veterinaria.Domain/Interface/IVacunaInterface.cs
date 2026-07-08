using Veterinaria.Domain.Entities;

namespace Veterinaria.Domain.Interface;

public interface IVacunaInterface
{
    Task<Vacuna?> GetByIdAsync(int id);
    Task<IEnumerable<Vacuna>> GetByMascotaIdAsync(int mascotaId);
    Task AddAsync(Vacuna vacuna);
    Task DeleteAsync(int id);
}
