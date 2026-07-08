using Veterinaria.Domain.Entities;

namespace Veterinaria.Domain.Interface;

public interface IMensajeInterface
{
    Task<Mensaje?> GetByIdAsync(int id);
    Task<IEnumerable<Mensaje>> GetByRemitenteAsync(int userId);
    Task<IEnumerable<Mensaje>> GetByDestinatarioAsync(int userId);
    Task<IEnumerable<Mensaje>> GetConversacionesVeterinarioAsync(int veterinarioUserId);
    Task AddAsync(Mensaje mensaje);
    Task UpdateAsync(Mensaje mensaje);
}
