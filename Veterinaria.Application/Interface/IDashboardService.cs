using Veterinaria.Application.DTOs.Dashboard;

namespace Veterinaria.Application.Interface;

public interface IDashboardService
{
    Task<DashboardClienteDto> GetDashboardClienteAsync(int clienteId);
    Task<DashboardVeterinarioDto> GetDashboardVeterinarioAsync(int veterinarioId);
}
