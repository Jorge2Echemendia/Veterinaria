using Veterinaria.Domain.Entities;

namespace Veterinaria.Domain.Interface;

public interface IHistorialMedicoInterface
{
    Task<HistorialMedico?> GetByIdAsync(int id);
    Task<IEnumerable<HistorialMedico>> GetByMascotaIdAsync(int mascotaId);
    Task AddAsync(HistorialMedico historial);
    Task DeleteAsync(int id);
}
