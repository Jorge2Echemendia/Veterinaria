using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Veterinaria.Application.DTOs.Vacuna;
using Veterinaria.Application.Interface;

namespace Veterinaria.API.Controllers;

[Route("api/vacunas")]
[ApiController]
[Authorize]
public class VacunasController : ControllerBase
{
    private readonly IVacunaService _vacunaService;

    public VacunasController(IVacunaService vacunaService)
    {
        _vacunaService = vacunaService;
    }

    [HttpGet("mascota/{mascotaId}")]
    public async Task<ActionResult> GetByMascota(int mascotaId)
    {
        var vacs = await _vacunaService.GetByMascotaIdAsync(mascotaId);
        return Ok(vacs);
    }

    [HttpPost]
    [Authorize(Roles = "Veterinario,Administrador")]
    public async Task<ActionResult> Create([FromBody] CrearVacunaDto dto)
    {
        var vac = await _vacunaService.CreateAsync(dto);
        return Ok(vac);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Veterinario,Administrador")]
    public async Task<IActionResult> Delete(int id)
    {
        await _vacunaService.DeleteAsync(id);
        return NoContent();
    }
}
