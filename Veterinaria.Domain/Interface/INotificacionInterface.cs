using Veterinaria.Domain.Entities;

namespace Veterinaria.Domain.Interface;

public interface INotificacionInterface
{
    Task<Notificacion?> GetByIdAsync(int id);
    Task<IEnumerable<Notificacion>> GetByUsuarioIdAsync(int usuarioId);
    Task<IEnumerable<Notificacion>> GetNoLeidasByUsuarioIdAsync(int usuarioId);
    Task AddAsync(Notificacion notificacion);
    Task MarkAsLeidaAsync(int id);
    Task<int> CountNoLeidasAsync(int usuarioId);
}
