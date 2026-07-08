using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Veterinaria.Application.DTOs.Medicamento;
using Veterinaria.Application.Interface;

namespace Veterinaria.API.Controllers;

[Route("api/medicamentos")]
[ApiController]
[Authorize]
public class MedicamentosController : ControllerBase
{
    private readonly IMedicamentoService _medicamentoService;

    public MedicamentosController(IMedicamentoService medicamentoService)
    {
        _medicamentoService = medicamentoService;
    }

    [HttpGet("consulta/{consultaId}")]
    public async Task<ActionResult> GetByConsulta(int consultaId)
    {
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
