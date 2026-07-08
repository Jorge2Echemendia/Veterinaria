using Veterinaria.Application.DTOs.Consulta;
using Veterinaria.Client.Interface;

namespace Veterinaria.Client.Service;

public class ConsultaService : IConsultaServiceApi
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ConsultaService> _logger;

    public ConsultaService(HttpClient httpClient, ILogger<ConsultaService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<List<ConsultaDto>> GetAllAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/consultas");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<ConsultaDto>>() ?? new List<ConsultaDto>();
            }
            _logger.LogWarning("Error al obtener consultas: {StatusCode}", response.StatusCode);
            return new List<ConsultaDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al conectar con API para obtener consultas");
            return new List<ConsultaDto>();
        }
    }

    public async Task<ConsultaDto?> GetByIdAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/consultas/{id}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<ConsultaDto>();
            }
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                _logger.LogWarning("Consulta con ID {Id} no encontrada", id);
                return null;
            }
            _logger.LogWarning("Error al obtener consulta ID {Id}: {StatusCode}", id, response.StatusCode);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al conectar con API para obtener consulta ID {Id}", id);
            return null;
        }
    }

    public async Task<List<ConsultaDto>> GetByMascotaAsync(int mascotaId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/consultas/mascota/{mascotaId}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<ConsultaDto>>() ?? new List<ConsultaDto>();
            }
            _logger.LogWarning("Error al obtener consultas de mascota {MascotaId}: {StatusCode}", mascotaId, response.StatusCode);
            return new List<ConsultaDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al conectar con API para obtener consultas de mascota");
            return new List<ConsultaDto>();
        }
    }

    public async Task<List<ConsultaDto>> GetByVeterinarioAsync(int veterinarioId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/consultas/veterinario/{veterinarioId}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<ConsultaDto>>() ?? new List<ConsultaDto>();
            }
            _logger.LogWarning("Error al obtener consultas del veterinario {VeterinarioId}: {StatusCode}", veterinarioId, response.StatusCode);
            return new List<ConsultaDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al conectar con API para obtener consultas del veterinario");
            return new List<ConsultaDto>();
        }
    }

    public async Task<ConsultaDto?> CreateAsync(ConsultaDto consultaDto)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/consultas/crear", consultaDto);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<ConsultaDto>();
            }
            _logger.LogWarning("Error al crear consulta: {StatusCode} - {Reason}", response.StatusCode, response.ReasonPhrase);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al conectar con API para crear consulta");
            return null;
        }
    }

    public async Task<bool> UpdateAsync(int id, ConsultaDto consultaDto)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"api/consultas/actualizar/{id}", consultaDto);
            if (response.IsSuccessStatusCode)
                return true;

            _logger.LogWarning("Error al actualizar consulta ID {Id}: {StatusCode}", id, response.StatusCode);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al conectar con API para actualizar consulta ID {Id}", id);
            return false;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"api/consultas/delete/{id}");
            if (response.IsSuccessStatusCode)
                return true;

            _logger.LogWarning("Error al eliminar consulta ID {Id}: {StatusCode}", id, response.StatusCode);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al conectar con API para eliminar consulta ID {Id}", id);
            return false;
        }
    }
}