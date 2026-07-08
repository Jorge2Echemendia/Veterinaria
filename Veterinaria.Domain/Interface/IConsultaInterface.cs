

using Veterinaria.Domain.Entities;

namespace Veterinaria.Domain.Interface;

public interface IConsultaInterface
{
    Task<Consulta?> GetByIdAsync(int id);
    Task<IEnumerable<Consulta>> GetAllAsync();
    Task<IEnumerable<Consulta>> GetByMascotaIdAsync(int mascotaId);
    Task<IEnumerable<Consulta>> GetByMascotaIdsAsync(List<int> mascotaIds);
    Task<IEnumerable<Consulta>> GetByVeterinarioIdAsync(int veterinarioId);
    Task<IEnumerable<Consulta>> GetByTipoConsultaIdAsync(int tipoConsultaId);
    Task AddAsync(Consulta consulta);
    Task UpdateAsync(Consulta consulta);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}