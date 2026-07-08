using System.Net.Http.Json;
using Veterinaria.Application.DTOs.Dashboard;
using Veterinaria.Client.Interface;

namespace Veterinaria.Client.Service;

public class DashboardService : IDashboardServiceApi
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<DashboardService> _logger;

    public DashboardService(HttpClient httpClient, ILogger<DashboardService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<DashboardClienteDto?> GetDashboardClienteAsync()
    {
        try { return await _httpClient.GetFromJsonAsync<DashboardClienteDto>("api/dashboard/cliente"); }
        catch (Exception ex) { _logger.LogError(ex, "Error al obtener dashboard cliente"); return null; }
    }

    public async Task<DashboardVeterinarioDto?> GetDashboardVeterinarioAsync()
    {
        try { return await _httpClient.GetFromJsonAsync<DashboardVeterinarioDto>("api/dashboard/veterinario"); }
        catch (Exception ex) { _logger.LogError(ex, "Error al obtener dashboard vet"); return null; }
    }
}
