using Veterinaria.Application.DTOs.Veterinaria;
using Veterinaria.Client.Interface;

namespace Veterinaria.Client.Service;

public class VeterinarioService : IVeterinariaServiceApi
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<VeterinarioService> _logger;

    public VeterinarioService(HttpClient httpClient, ILogger<VeterinarioService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<List<VeterinariaDtos>> GetAllAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/veterinaria");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<VeterinariaDtos>>() ?? new List<VeterinariaDtos>();
            }
            _logger.LogWarning("Error al obtener veterinarios: {StatusCode}", response.StatusCode);
            return new List<VeterinariaDtos>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al conectar con API para obtener veterinarios");
            return new List<VeterinariaDtos>();
        }
    }

    public async Task<VeterinariaDtos?> GetByIdAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/veterinaria/{id}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<VeterinariaDtos>();
            }
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                _logger.LogWarning("Veterinario con ID {Id} no encontrado", id);
                return null;
            }
            _logger.LogWarning("Error al obtener veterinario ID {Id}: {StatusCode}", id, response.StatusCode);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al conectar con API para obtener veterinario ID {Id}", id);
            return null;
        }
    }

    public async Task<VeterinariaDtos?> GetByUserAsync(int userId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/veterinaria/usuario/{userId}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<VeterinariaDtos>();
            }
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                _logger.LogWarning("Veterinario por usuario {UserId} no encontrado", userId);
                return null;
            }
            _logger.LogWarning("Error al obtener veterinario por usuario {UserId}: {StatusCode}", userId, response.StatusCode);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al conectar con API para obtener veterinario por usuario");
            return null;
        }
    }

    public async Task<VeterinariaDtos?> CreateAsync(VeterinariaDtos veterinariaDtos)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/veterinaria", veterinariaDtos);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<VeterinariaDtos>();
            }
            _logger.LogWarning("Error al crear veterinario: {StatusCode} - {Reason}", response.StatusCode, response.ReasonPhrase);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al conectar con API para crear veterinario");
            return null;
        }
    }

    public async Task<bool> UpdateAsync(int id, VeterinariaDtos veterinariaDtos)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"api/veterinaria/{id}", veterinariaDtos);
            if (response.IsSuccessStatusCode)
                return true;

            _logger.LogWarning("Error al actualizar veterinario ID {Id}: {StatusCode}", id, response.StatusCode);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al conectar con API para actualizar veterinario ID {Id}", id);
            return false;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"api/veterinaria/{id}");
            if (response.IsSuccessStatusCode)
                return true;

            _logger.LogWarning("Error al eliminar veterinario ID {Id}: {StatusCode}", id, response.StatusCode);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al conectar con API para eliminar veterinario ID {Id}", id);
            return false;
        }
    }
}