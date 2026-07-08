using System.Net.Http.Json;
using Veterinaria.Application.DTOs.Vacuna;
using Veterinaria.Client.Interface;

namespace Veterinaria.Client.Service;

public class VacunaService : IVacunaServiceApi
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<VacunaService> _logger;

    public VacunaService(HttpClient httpClient, ILogger<VacunaService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<List<VacunaDto>> GetByMascotaIdAsync(int mascotaId)
    {
        try { return await _httpClient.GetFromJsonAsync<List<VacunaDto>>($"api/vacunas/mascota/{mascotaId}") ?? new(); }
        catch (Exception ex) { _logger.LogError(ex, "Error al obtener vacunas"); return new(); }
    }

    public async Task<VacunaDto?> CreateAsync(CrearVacunaDto dto)
    {
        try { var r = await _httpClient.PostAsJsonAsync("api/vacunas", dto); return r.IsSuccessStatusCode ? await r.Content.ReadFromJsonAsync<VacunaDto>() : null; }
        catch (Exception ex) { _logger.LogError(ex, "Error al crear vacuna"); return null; }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        try { return (await _httpClient.DeleteAsync($"api/vacunas/{id}")).IsSuccessStatusCode; }
        catch (Exception ex) { _logger.LogError(ex, "Error al eliminar vacuna"); return false; }
    }
}
