using System.Net.Http.Json;
using Veterinaria.Application.DTOs.Notificacion;
using Veterinaria.Client.Interface;

namespace Veterinaria.Client.Service;

public class NotificacionService : INotificacionServiceApi
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<NotificacionService> _logger;

    public NotificacionService(HttpClient httpClient, ILogger<NotificacionService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<List<NotificacionDto>> GetAllAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/notificaciones");
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<List<NotificacionDto>>() ?? new();
            return new();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener notificaciones");
            return new();
        }
    }

    public async Task<List<NotificacionDto>> GetNoLeidasAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/notificaciones/no-leidas");
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<List<NotificacionDto>>() ?? new();
            return new();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener notificaciones no leídas");
            return new();
        }
    }

    public async Task<int> CountNoLeidasAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/notificaciones/count-no-leidas");
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<int>();
            return 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al contar notificaciones no leídas");
            return 0;
        }
    }

    public async Task MarkAsLeidaAsync(int id)
    {
        try
        {
            await _httpClient.PutAsync($"api/notificaciones/{id}/leer", null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al marcar notificación como leída");
        }
    }

    public async Task<bool> EnviarMensajeAsync(int veterinarioId, string mensaje, string tipoConsulta)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/notificaciones/enviar-mensaje",
                new { VeterinarioId = veterinarioId, Mensaje = mensaje, TipoConsulta = tipoConsulta });
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al enviar mensaje");
            return false;
        }
    }
}
