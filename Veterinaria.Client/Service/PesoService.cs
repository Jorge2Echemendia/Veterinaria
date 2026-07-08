using System.Net.Http.Json;
using Veterinaria.Application.DTOs.PesoHistorial;
using Veterinaria.Client.Interface;

namespace Veterinaria.Client.Service;

public class PesoService : IPesoServiceApi
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<PesoService> _logger;

    public PesoService(HttpClient httpClient, ILogger<PesoService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<List<PesoHistorialDto>> GetByMascotaIdAsync(int mascotaId)
    {
        try { return await _httpClient.GetFromJsonAsync<List<PesoHistorialDto>>($"api/peso/mascota/{mascotaId}") ?? new(); }
        catch (Exception ex) { _logger.LogError(ex, "Error al obtener peso"); return new(); }
    }

    public async Task<PesoHistorialDto?> CreateAsync(CrearPesoDto dto)
    {
        try { var r = await _httpClient.PostAsJsonAsync("api/peso", dto); return r.IsSuccessStatusCode ? await r.Content.ReadFromJsonAsync<PesoHistorialDto>() : null; }
        catch (Exception ex) { _logger.LogError(ex, "Error al crear peso"); return null; }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        try { return (await _httpClient.DeleteAsync($"api/peso/{id}")).IsSuccessStatusCode; }
        catch (Exception ex) { _logger.LogError(ex, "Error al eliminar peso"); return false; }
    }
}
