using System.Net.Http.Json;
using Veterinaria.Application.DTOs.Medicamento;
using Veterinaria.Client.Interface;

namespace Veterinaria.Client.Service;

public class MedicamentoService : IMedicamentoServiceApi
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<MedicamentoService> _logger;

    public MedicamentoService(HttpClient httpClient, ILogger<MedicamentoService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<List<MedicamentoDto>> GetByConsultaIdAsync(int consultaId)
    {
        try { return await _httpClient.GetFromJsonAsync<List<MedicamentoDto>>($"api/medicamentos/consulta/{consultaId}") ?? new(); }
        catch (Exception ex) { _logger.LogError(ex, "Error al obtener medicamentos"); return new(); }
    }

    public async Task<MedicamentoDto?> CreateAsync(CrearMedicamentoDto dto)
    {
        try { var r = await _httpClient.PostAsJsonAsync("api/medicamentos", dto); return r.IsSuccessStatusCode ? await r.Content.ReadFromJsonAsync<MedicamentoDto>() : null; }
        catch (Exception ex) { _logger.LogError(ex, "Error al crear medicamento"); return null; }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        try { return (await _httpClient.DeleteAsync($"api/medicamentos/{id}")).IsSuccessStatusCode; }
        catch (Exception ex) { _logger.LogError(ex, "Error al eliminar medicamento"); return false; }
    }
}
