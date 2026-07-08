using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Veterinaria.Application.DTOs.Veterinaria;
using Veterinaria.Application.Interface;
using Veterinaria.Domain.Entities;

namespace Veterinaria.API.Controllers;

[Route("api/veterinaria")]
[ApiController]
[Authorize]
public class VeterinariaController : ControllerBase
{
    private readonly IVeterinariaService _veterinariaService;
    private readonly ILogger<VeterinariaController> _logger;

    public VeterinariaController(IVeterinariaService veterinariaService, ILogger<VeterinariaController> logger)
    {
        _veterinariaService = veterinariaService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<VeterinariaDtos>>> GetAll()
    {
        try
        {
            var veterinarios = await _veterinariaService.GetAllVeterinariaAsync();
            return Ok(veterinarios);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener veterinarios");
            return StatusCode(500, "Error interno en el servidor");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<VeterinariaDtos>> GetById(int id)
    {
        try
        {
            var veterinario = await _veterinariaService.GetByIdVeterinariaAsync(id);
            if (veterinario == null) return NotFound();
            return Ok(veterinario);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener veterinario ID {Id}", id);
            return StatusCode(500, "Error interno en el servidor");
        }
    }

    [HttpGet("usuario/{id}")]
    public async Task<ActionResult<VeterinariaDtos>> GetByUserId(int id)
    {
        try
        {
            var veterinario = await _veterinariaService.GetByUserIdVeterinariaAsync(id);
            if (veterinario == null) return NotFound();
            return Ok(veterinario);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener veterinario por usuario {Id}", id);
            return StatusCode(500, "Error interno en el servidor");
        }
    }

    [HttpPost]
    [Authorize(Roles = "Veterinario")]
    public async Task<ActionResult<VeterinariaDtos>> Create(VeterinariaDtos veterinariaDtos)
    {
        try
        {
            var crearVeterinario = await _veterinariaService.AddVeterinariaAsync(veterinariaDtos);
            return CreatedAtAction(nameof(GetById), new { id = crearVeterinario.Id }, crearVeterinario);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear veterinario");
            return StatusCode(500, "Error interno en el servidor");
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, VeterinariaDtos veterinariaDtos)
    {
        try
        {
            veterinariaDtos.Id = id;
            await _veterinariaService.UpdateVeterinariaAsync(veterinariaDtos);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar veterinario ID {Id}", id);
            return StatusCode(500, "Error interno del servidor");
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Veterinario,Administrador")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _veterinariaService.DeleteVeterinariaAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar veterinario ID {Id}", id);
            return StatusCode(500, "Error interno del servidor");
        }
    }
}