using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Veterinaria.Application.DTOs.PesoHistorial;
using Veterinaria.Application.Interface;

namespace Veterinaria.API.Controllers;

[Route("api/peso")]
[ApiController]
[Authorize]
public class PesoController : ControllerBase
{
    private readonly IPesoHistorialService _pesoService;

    public PesoController(IPesoHistorialService pesoService)
    {
        _pesoService = pesoService;
    }

    [HttpGet("mascota/{mascotaId}")]
    public async Task<ActionResult> GetByMascota(int mascotaId)
    {
        var pesos = await _pesoService.GetByMascotaIdAsync(mascotaId);
        return Ok(pesos);
    }

    [HttpPost]
    public async Task<ActionResult> Create([FromBody] CrearPesoDto dto)
    {
        var peso = await _pesoService.CreateAsync(dto);
        return Ok(peso);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Veterinario,Administrador")]
    public async Task<IActionResult> Delete(int id)
    {
        await _pesoService.DeleteAsync(id);
        return NoContent();
    }
}
