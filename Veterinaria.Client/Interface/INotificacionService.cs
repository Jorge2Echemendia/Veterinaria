using Veterinaria.Application.DTOs.Notificacion;

namespace Veterinaria.Client.Interface;

public interface INotificacionServiceApi
{
    Task<List<NotificacionDto>> GetAllAsync();
    Task<List<NotificacionDto>> GetNoLeidasAsync();
    Task<int> CountNoLeidasAsync();
    Task MarkAsLeidaAsync(int id);
    Task<bool> EnviarMensajeAsync(int veterinarioId, string mensaje, string tipoConsulta);
}
