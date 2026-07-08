using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Veterinaria.Application.Interface;

namespace Veterinaria.API.Controllers;

[Route("api/dashboard")]
[ApiController]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("cliente")]
    [Authorize(Roles = "Cliente")]
    public async Task<ActionResult> GetDashboardCliente()
    {
        var clienteIdClaim = User.FindFirst("ClienteId");
        if (clienteIdClaim == null) return Unauthorized();
        var dashboard = await _dashboardService.GetDashboardClienteAsync(int.Parse(clienteIdClaim.Value));
        return Ok(dashboard);
    }

    [HttpGet("veterinario")]
    [Authorize(Roles = "Veterinario")]
    public async Task<ActionResult> GetDashboardVeterinario()
    {
        var vetIdClaim = User.FindFirst("VeterinarioId");
        if (vetIdClaim == null) return Unauthorized();
        var dashboard = await _dashboardService.GetDashboardVeterinarioAsync(int.Parse(vetIdClaim.Value));
        return Ok(dashboard);
    }
}
