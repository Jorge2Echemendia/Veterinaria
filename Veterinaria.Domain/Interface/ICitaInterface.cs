using Veterinaria.Domain.Entities;

namespace Veterinaria.Domain.Interface;

public interface ICitaInterface
{
    Task<Cita?> GetByIdAsync(int id);
    Task<IEnumerable<Cita>> GetByClienteIdAsync(int clienteId);
    Task<IEnumerable<Cita>> GetByVeterinarioIdAsync(int veterinarioId);
    Task<IEnumerable<Cita>> GetPendientesByVeterinarioIdAsync(int veterinarioId);
    Task<IEnumerable<Cita>> GetConflictosAsync(int veterinarioId, DateTime fecha, TimeSpan inicio, TimeSpan fin);
    Task AddAsync(Cita cita);
    Task UpdateAsync(Cita cita);
}
