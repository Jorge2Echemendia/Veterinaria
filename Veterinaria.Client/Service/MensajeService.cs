using System.Net.Http.Json;
using Veterinaria.Application.DTOs.Mensaje;
using Veterinaria.Client.Interface;

namespace Veterinaria.Client.Service;

public class MensajeService : IMensajeServiceApi
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<MensajeService> _logger;

    public MensajeService(HttpClient httpClient, ILogger<MensajeService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<List<MensajeDto>> GetMensajesClienteAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/mensajes/cliente");
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<List<MensajeDto>>() ?? new();
            return new();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener mensajes del cliente");
            return new();
        }
    }

    public async Task<List<MensajeDto>> GetMensajesVeterinarioAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/mensajes/veterinario");
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<List<MensajeDto>>() ?? new();
            return new();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener mensajes del veterinario");
            return new();
        }
    }

    public async Task<MensajeDto?> GetByIdAsync(int id)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<MensajeDto>($"api/mensajes/{id}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener mensaje {Id}", id);
            return null;
        }
    }

    public async Task<MensajeDto?> EnviarAsync(EnviarMensajeRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/mensajes/enviar", request);
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<MensajeDto>();
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al enviar mensaje");
            return null;
        }
    }

    public async Task<MensajeDto?> ResponderAsync(int id, string respuesta)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"api/mensajes/{id}/responder", new { Respuesta = respuesta });
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<MensajeDto>();
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al responder mensaje {Id}", id);
            return null;
        }
    }
}
