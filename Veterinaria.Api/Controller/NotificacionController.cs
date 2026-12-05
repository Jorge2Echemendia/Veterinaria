using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Veterinaria.API.Hubs;
using Veterinaria.Application.Interface;
using Veterinaria.Application.DTOs.Notificacion;
using Veterinaria.Domain.Enums;
using Veterinaria.Domain.Interface;
using Veterinaria.Domain.Repositories;

namespace Veterinaria.API.Controllers;

[Route("api/notificaciones")]
[ApiController]
[Authorize]
public class NotificacionController : ControllerBase
{
    private readonly INotificacionService _notificacionService;
    private readonly IVeterinarioInterface _veterinarioRepository;
    private readonly INotificacionInterface _notificacionRepository;
    private readonly IHubContext<NotificationHub> _hubContext;
    private readonly ILogger<NotificacionController> _logger;

    public NotificacionController(INotificacionService notificacionService, IVeterinarioInterface veterinarioRepository,
        INotificacionInterface notificacionRepository, IHubContext<NotificationHub> hubContext,
        ILogger<NotificacionController> logger)
    {
        _notificacionService = notificacionService;
        _veterinarioRepository = veterinarioRepository;
        _notificacionRepository = notificacionRepository;
        _hubContext = hubContext;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult> GetAll()
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var notificaciones = await _notificacionService.GetByUsuarioAsync(userId);
        return Ok(notificaciones);
    }

    [HttpGet("no-leidas")]
    public async Task<ActionResult> GetNoLeidas()
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var notificaciones = await _notificacionService.GetNoLeidasAsync(userId);
        return Ok(notificaciones);
    }

    [HttpGet("count-no-leidas")]
    public async Task<ActionResult<int>> CountNoLeidas()
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var count = await _notificacionService.CountNoLeidasAsync(userId);
        return Ok(count);
    }

    [HttpPost("test")]
    public async Task<IActionResult> TestNotification()
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var notificacion = await _notificacionService.CreateAsync(
            userId,
            TipoNotificacion.SolicitudConsulta,
            "Esta es una notificación de prueba — si ves esto, SignalR funciona correctamente.",
            0
        );

        _logger.LogInformation("Enviando notificación de prueba al grupo user_{UserId}", userId);
        await _hubContext.Clients.Group($"user_{userId}").SendAsync("RecibirNotificacion", notificacion);

        return Ok(new { message = "Notificación de prueba enviada", userId });
    }

    [HttpPut("{id}/leer")]
    public async Task<IActionResult> MarkAsLeida(int id)
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var notificacion = await _notificacionRepository.GetByIdAsync(id);
        if (notificacion == null) return NotFound();

        // Cada usuario solo puede marcar como leídas sus propias notificaciones.
        if (notificacion.UsuarioId != userId && !User.IsInRole("Administrador"))
            return Forbid();

        await _notificacionService.MarkAsLeidaAsync(id);
        return NoContent();
    }

    [HttpPost("enviar-mensaje")]
    [Authorize(Roles = "Cliente")]
    public async Task<IActionResult> EnviarMensaje([FromBody] EnviarMensajeDto dto)
    {
        try
        {
            var veterinario = await _veterinarioRepository.GetByIdAsync(dto.VeterinarioId);
            if (veterinario == null)
                return NotFound("Veterinario no encontrado");

            var notificacion = await _notificacionService.CreateAsync(
                veterinario.UserId,
                TipoNotificacion.SolicitudConsulta,
                dto.Mensaje,
                dto.VeterinarioId
            );

            await _hubContext.Clients.Group($"user_{veterinario.UserId}").SendAsync("RecibirNotificacion", notificacion);
            return Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al enviar mensaje");
            return StatusCode(500, "Error interno del servidor");
        }
    }
}
