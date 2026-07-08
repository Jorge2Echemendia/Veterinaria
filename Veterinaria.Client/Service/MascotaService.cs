using System.Net.Http.Json;
using Veterinaria.Application.DTOs.Mascota;
using Veterinaria.Client.Interface;
using Veterinaria.Client.Util;

namespace Veterinaria.Client.Service;

public class MascotaService : IMascotaServiceApi
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<MascotaService> _logger;

    //private readonly SetAuthorizationHeader _setAuthorizationHeader;

    public MascotaService(HttpClient httpClient, ILogger<MascotaService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
       // _setAuthorizationHeader = setAuthorizationHeader;
    }

    public async Task<List<MascotaDto>> GetAllAsync()
    {
        try
        {
            //await _setAuthorizationHeader.SendAsync();
            var response = await _httpClient.GetAsync("api/mascotas");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<MascotaDto>>() ?? new List<MascotaDto>();
            }
            _logger.LogWarning("Error al obtener mascotas: {StatusCode}", response.StatusCode);
            return new List<MascotaDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al conectar con API para obtener mascotas");
            return new List<MascotaDto>();
        }
    }

    public async Task<MascotaDto?> GetByIdAsync(int id)
    {
        try
        { //await _setAuthorizationHeader.SendAsync();
            var response = await _httpClient.GetAsync($"api/mascotas/{id}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<MascotaDto>();
            }
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                _logger.LogWarning("Mascota con ID {Id} no encontrada", id);
                return null;
            }
            _logger.LogWarning("Error al obtener mascota ID {Id}: {StatusCode}", id, response.StatusCode);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al conectar con API para obtener mascota ID {Id}", id);
            return null;
        }
    }

    public async Task<MascotaDto?> CreateAsync(MascotaDto mascotaDto)
    {
        try
        { //await _setAuthorizationHeader.SendAsync();
            var response = await _httpClient.PostAsJsonAsync("api/mascotas/crear", mascotaDto);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<MascotaDto>();
            }
            _logger.LogWarning("Error al crear mascota: {StatusCode} - {Reason}", 
                response.StatusCode, response.ReasonPhrase);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al conectar con API para crear mascota");
            return null;
        }
    }

    public async Task<bool> UpdateAsync(int id, MascotaDto mascotaDto)
    {
        try
        { //await _setAuthorizationHeader.SendAsync();
            var response = await _httpClient.PutAsJsonAsync($"api/mascotas/actualizar/{id}", mascotaDto);
            if (response.IsSuccessStatusCode)
                return true;
            
            _logger.LogWarning("Error al actualizar mascota ID {Id}: {StatusCode}", id, response.StatusCode);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al conectar con API para actualizar mascota ID {Id}", id);
            return false;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        try
        { //await _setAuthorizationHeader.SendAsync();
            var response = await _httpClient.DeleteAsync($"api/mascotas/delete/{id}");
            if (response.IsSuccessStatusCode)
                return true;
            
            _logger.LogWarning("Error al eliminar mascota ID {Id}: {StatusCode}", id, response.StatusCode);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al conectar con API para eliminar mascota ID {Id}", id);
            return false;
        }
    }

    public async Task<List<MascotaDto>> GetByClienteAsync(int clienteId)
    {
        try
        { //await _setAuthorizationHeader.SendAsync();
            var response = await _httpClient.GetAsync($"api/mascotas/cliente/{clienteId}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<MascotaDto>>() ?? new List<MascotaDto>();
            }
            _logger.LogWarning("Error al obtener mascotas del cliente {ClienteId}: {StatusCode}", 
                clienteId, response.StatusCode);
            return new List<MascotaDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al conectar con API para obtener mascotas del cliente {ClienteId}", clienteId);
            return new List<MascotaDto>();
        }
    }
}