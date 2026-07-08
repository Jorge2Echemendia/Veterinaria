using Veterinaria.Application.DTOs.Dashboard;

namespace Veterinaria.Client.Interface;

public interface IDashboardServiceApi
{
    Task<DashboardClienteDto?> GetDashboardClienteAsync();
    Task<DashboardVeterinarioDto?> GetDashboardVeterinarioAsync();
}
