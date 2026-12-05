using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Veterinaria.API.Security;
using Veterinaria.Application.DTOs.PesoHistorial;
using Veterinaria.Application.Interface;

namespace Veterinaria.API.Controllers;

[Route("api/peso")]
[ApiController]
[Authorize]
public class PesoController : ControllerBase
{
    private readonly IPesoHistorialService _pesoService;
    private readonly CurrentUserAccess _access;

    public PesoController(IPesoHistorialService pesoService, CurrentUserAccess access)
    {
        _pesoService = pesoService;
        _access = access;
    }

    [HttpGet("mascota/{mascotaId}")]
    public async Task<ActionResult> GetByMascota(int mascotaId)
    {
        if (!await _access.CanAccessMascotaAsync(mascotaId))
            return Forbid();

        var pesos = await _pesoService.GetByMascotaIdAsync(mascotaId);
        return Ok(pesos);
    }

    [HttpPost]
    public async Task<ActionResult> Create([FromBody] CrearPesoDto dto)
    {
        if (!await _access.CanAccessMascotaAsync(dto.MascotaId))
            return Forbid();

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
