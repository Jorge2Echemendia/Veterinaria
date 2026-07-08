using Veterinaria.Application.DTOs.Notificacion;
using Veterinaria.Domain.Enums;

namespace Veterinaria.Application.Interface;

public interface INotificacionService
{
    Task<IEnumerable<NotificacionDto>> GetByUsuarioAsync(int usuarioId);
    Task<IEnumerable<NotificacionDto>> GetNoLeidasAsync(int usuarioId);
    Task<NotificacionDto> CreateAsync(int usuarioId, TipoNotificacion tipo, string mensaje, int referenciaId);
    Task MarkAsLeidaAsync(int id);
    Task<int> CountNoLeidasAsync(int usuarioId);
}
