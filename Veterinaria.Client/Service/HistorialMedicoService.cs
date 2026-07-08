using System.Net.Http.Json;
using Veterinaria.Application.DTOs.HistorialMedico;
using Veterinaria.Client.Interface;

namespace Veterinaria.Client.Service;

public class HistorialMedicoService : IHistorialMedicoServiceApi
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<HistorialMedicoService> _logger;

    public HistorialMedicoService(HttpClient httpClient, ILogger<HistorialMedicoService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<List<HistorialMedicoDto>> GetByMascotaAsync(int mascotaId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/historial/{mascotaId}");
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<List<HistorialMedicoDto>>() ?? new();
            return new();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener historial de mascota {MascotaId}", mascotaId);
            return new();
        }
    }

    public async Task<HistorialMedicoDto?> UploadAsync(int mascotaId, Stream fileStream, string fileName, string? descripcion)
    {
        try
        {
            using var content = new MultipartFormDataContent();
            content.Add(new StreamContent(fileStream), "file", fileName);
            if (!string.IsNullOrEmpty(descripcion))
                content.Add(new StringContent(descripcion), "descripcion");

            var response = await _httpClient.PostAsync($"api/historial/upload/{mascotaId}", content);
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<HistorialMedicoDto>();
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al subir archivo al historial de mascota {MascotaId}", mascotaId);
            return null;
        }
    }

    public async Task<byte[]?> ExportarPdfAsync(int mascotaId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/historial/exportar/{mascotaId}");
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadAsByteArrayAsync();
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al exportar PDF de mascota {MascotaId}", mascotaId);
            return null;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"api/historial/{id}");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar registro de historial {Id}", id);
            return false;
        }
    }
}
