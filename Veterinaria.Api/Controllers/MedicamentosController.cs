using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Veterinaria.API.Security;
using Veterinaria.Application.DTOs.Medicamento;
using Veterinaria.Application.Interface;
using Veterinaria.Application.Interfaces;

namespace Veterinaria.API.Controllers;

[Route("api/medicamentos")]
[ApiController]
[Authorize]
public class MedicamentosController : ControllerBase
{
    private readonly IMedicamentoService _medicamentoService;
    private readonly IConsultaService _consultaService;
    private readonly CurrentUserAccess _access;

    public MedicamentosController(IMedicamentoService medicamentoService,
        IConsultaService consultaService, CurrentUserAccess access)
    {
        _medicamentoService = medicamentoService;
        _consultaService = consultaService;
        _access = access;
    }

    [HttpGet("consulta/{consultaId}")]
    public async Task<ActionResult> GetByConsulta(int consultaId)
    {
        var consulta = await _consultaService.GetConsultaByIdAsync(consultaId);
        if (consulta == null) return NotFound();

        if (!await _access.CanAccessMascotaAsync(consulta.MascotaId))
            return Forbid();

        var meds = await _medicamentoService.GetByConsultaIdAsync(consultaId);
        return Ok(meds);
    }

    [HttpPost]
    [Authorize(Roles = "Veterinario,Administrador")]
    public async Task<ActionResult> Create([FromBody] CrearMedicamentoDto dto)
    {
        var med = await _medicamentoService.CreateAsync(dto);
        return Ok(med);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Veterinario,Administrador")]
    public async Task<IActionResult> Delete(int id)
    {
        await _medicamentoService.DeleteAsync(id);
        return NoContent();
    }
}
