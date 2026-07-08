using System.Net.Http.Json;
using Veterinaria.Application.DTOs.Cita;
using Veterinaria.Client.Interface;

namespace Veterinaria.Client.Service;

public class CitaService : ICitaServiceApi
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<CitaService> _logger;

    public CitaService(HttpClient httpClient, ILogger<CitaService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<List<CitaDto>> GetMisCitasAsync()
    {
        try { return await _httpClient.GetFromJsonAsync<List<CitaDto>>("api/citas/cliente") ?? new(); }
        catch (Exception ex) { _logger.LogError(ex, "Error al obtener citas"); return new(); }
    }

    public async Task<List<CitaDto>> GetCitasVeterinarioAsync()
    {
        try { return await _httpClient.GetFromJsonAsync<List<CitaDto>>("api/citas/veterinario") ?? new(); }
        catch (Exception ex) { _logger.LogError(ex, "Error al obtener citas del vet"); return new(); }
    }

    public async Task<List<CitaDto>> GetPendientesAsync()
    {
        try { return await _httpClient.GetFromJsonAsync<List<CitaDto>>("api/citas/pendientes") ?? new(); }
        catch (Exception ex) { _logger.LogError(ex, "Error al obtener citas pendientes"); return new(); }
    }

    public async Task<CitaDto?> SolicitarAsync(SolicitarCitaDto dto)
    {
        try { var r = await _httpClient.PostAsJsonAsync("api/citas", dto); return r.IsSuccessStatusCode ? await r.Content.ReadFromJsonAsync<CitaDto>() : null; }
        catch (Exception ex) { _logger.LogError(ex, "Error al solicitar cita"); return null; }
    }

    public async Task<CitaDto?> ConfirmarAsync(int id)
    {
        try { var r = await _httpClient.PutAsync($"api/citas/{id}/confirmar", null); return r.IsSuccessStatusCode ? await r.Content.ReadFromJsonAsync<CitaDto>() : null; }
        catch (Exception ex) { _logger.LogError(ex, "Error al confirmar cita"); return null; }
    }

    public async Task<CitaDto?> RechazarAsync(int id)
    {
        try { var r = await _httpClient.PutAsync($"api/citas/{id}/rechazar", null); return r.IsSuccessStatusCode ? await r.Content.ReadFromJsonAsync<CitaDto>() : null; }
        catch (Exception ex) { _logger.LogError(ex, "Error al rechazar cita"); return null; }
    }

    public async Task<CitaDto?> CancelarAsync(int id)
    {
        try { var r = await _httpClient.PutAsync($"api/citas/{id}/cancelar", null); return r.IsSuccessStatusCode ? await r.Content.ReadFromJsonAsync<CitaDto>() : null; }
        catch (Exception ex) { _logger.LogError(ex, "Error al cancelar cita"); return null; }
    }
}
