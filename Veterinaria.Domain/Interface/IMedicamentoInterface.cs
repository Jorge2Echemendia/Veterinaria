using Veterinaria.Domain.Entities;

namespace Veterinaria.Domain.Interface;

public interface IMedicamentoInterface
{
    Task<Medicamento?> GetByIdAsync(int id);
    Task<IEnumerable<Medicamento>> GetByConsultaIdAsync(int consultaId);
    Task AddAsync(Medicamento medicamento);
    Task DeleteAsync(int id);
}
