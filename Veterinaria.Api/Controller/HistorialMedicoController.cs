using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Veterinaria.API.Security;
using Veterinaria.API.Services;
using Veterinaria.Application.Interface;
using Veterinaria.Application.Interfaces;

namespace Veterinaria.API.Controllers;

[Route("api/historial")]
[ApiController]
[Authorize]
public class HistorialMedicoController : ControllerBase
{
    private readonly IHistorialMedicoService _historialService;
    private readonly IMascotaService _mascotaService;
    private readonly IConsultaService _consultaService;
    private readonly ImageKitService _imageKit;
    private readonly PdfExportService _pdfExport;
    private readonly CurrentUserAccess _access;
    private readonly ILogger<HistorialMedicoController> _logger;

    public HistorialMedicoController(IHistorialMedicoService historialService, IMascotaService mascotaService,
        IConsultaService consultaService, ImageKitService imageKit, PdfExportService pdfExport,
        CurrentUserAccess access, ILogger<HistorialMedicoController> logger)
    {
        _historialService = historialService;
        _mascotaService = mascotaService;
        _consultaService = consultaService;
        _imageKit = imageKit;
        _pdfExport = pdfExport;
        _access = access;
        _logger = logger;
    }

    [HttpGet("{mascotaId}")]
    public async Task<ActionResult> GetByMascota(int mascotaId)
    {
        if (!await _access.CanAccessMascotaAsync(mascotaId))
            return Forbid();

        var registros = await _historialService.GetByMascotaAsync(mascotaId);
        return Ok(registros);
    }

    [HttpPost("upload/{mascotaId}")]
    [Authorize(Roles = "Cliente,Administrador")]
    [RequestSizeLimit(20 * 1024 * 1024)]
    public async Task<ActionResult> Upload(int mascotaId, IFormFile file, [FromForm] string? descripcion)
    {
        try
        {
            if (file == null || file.Length == 0)
                return BadRequest("Debe seleccionar un archivo");

            if (!await _access.CanAccessMascotaAsync(mascotaId))
                return Forbid();

            var allowedTypes = new[] { ".pdf", ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedTypes.Contains(ext))
                return BadRequest("Tipo de archivo no permitido. Solo PDF e imágenes.");

            using var stream = file.OpenReadStream();
            var url = await _imageKit.SubirArchivoAsync(stream, file.FileName);
            if (url == null)
                return StatusCode(500, "Error al subir archivo a la nube");

            var tipo = ext == ".pdf" ? "PDF" : "Imagen";
            var resultado = await _historialService.AddAsync(mascotaId, tipo, descripcion ?? "", url);

            return Ok(resultado);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al subir archivo al historial");
            return StatusCode(500, "Error interno del servidor");
        }
    }

    [HttpGet("exportar/{mascotaId}")]
    [Authorize(Roles = "Veterinario,Administrador")]
    public async Task<ActionResult> ExportarPdf(int mascotaId)
    {
        try
        {
            if (!await _access.CanAccessMascotaAsync(mascotaId))
                return Forbid();

            var mascota = await _mascotaService.GetMascotaByIdAsync(mascotaId);
            if (mascota == null)
                return NotFound("Mascota no encontrada");

            var consultas = await _consultaService.GetConsultasByMascotaAsync(mascotaId);
            var archivos = await _historialService.GetByMascotaAsync(mascotaId);

            var pdf = _pdfExport.GenerarHistorialMedico(mascota, consultas, archivos);

            return File(pdf, "application/pdf", $"historial_{mascota.Nombre}_{DateTime.Now:yyyyMMdd}.pdf");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al exportar PDF de mascota {MascotaId}", mascotaId);
            return StatusCode(500, "Error al generar PDF");
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Veterinario,Administrador")]
    public async Task<IActionResult> Delete(int id)
    {
        await _historialService.DeleteAsync(id);
        return NoContent();
    }
}
