using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Veterinaria.API.Hubs;
using Veterinaria.Application.DTOs.Mensaje;
using Veterinaria.Application.Interface;

namespace Veterinaria.API.Controllers;

[Route("api/mensajes")]
[ApiController]
[Authorize]
public class MensajesController : ControllerBase
{
    private readonly IMensajeService _mensajeService;
    private readonly IHubContext<NotificationHub> _hubContext;
    private readonly ILogger<MensajesController> _logger;

    public MensajesController(IMensajeService mensajeService, IHubContext<NotificationHub> hubContext, ILogger<MensajesController> logger)
    {
        _mensajeService = mensajeService;
        _hubContext = hubContext;
        _logger = logger;
    }

    private int GetUserId()
    {
        var claim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(claim, out var id) ? id : 0;
    }

    [HttpGet("cliente")]
    [Authorize(Roles = "Cliente")]
    public async Task<ActionResult> GetMensajesCliente()
    {
        var userId = GetUserId();
        var mensajes = await _mensajeService.GetMensajesClienteAsync(userId);
        return Ok(mensajes);
    }

    [HttpGet("veterinario")]
    [Authorize(Roles = "Veterinario")]
    public async Task<ActionResult> GetMensajesVeterinario()
    {
        var userId = GetUserId();
        var mensajes = await _mensajeService.GetMensajesVeterinarioAsync(userId);
        return Ok(mensajes);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult> GetById(int id)
    {
        var mensaje = await _mensajeService.GetByIdAsync(id);
        if (mensaje == null) return NotFound();

        var userId = GetUserId();
        if (!User.IsInRole("Administrador") && mensaje.RemitenteId != userId && mensaje.DestinatarioId != userId)
            return Forbid();

        return Ok(mensaje);
    }

    [HttpPost("enviar")]
    [Authorize(Roles = "Cliente")]
    public async Task<ActionResult> Enviar(EnviarMensajeRequest request)
    {
        try
        {
            var userId = GetUserId();
            if (userId == 0) return Unauthorized();

            var mensaje = await _mensajeService.EnviarAsync(request, userId);

            await _hubContext.Clients.Group($"user_{request.DestinatarioId}")
                .SendAsync("RecibirNotificacion", new
                {
                    Tipo = "SolicitudConsulta",
                    Mensaje = request.MensajeTexto,
                    ReferenciaId = mensaje.Id
                });

            return Ok(mensaje);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al enviar mensaje");
            return StatusCode(500, "Error al enviar mensaje");
        }
    }

    [HttpPut("{id}/responder")]
    [Authorize(Roles = "Veterinario")]
    public async Task<ActionResult> Responder(int id, ResponderMensajeRequest request)
    {
        try
        {
            var userId = GetUserId();
            var mensaje = await _mensajeService.ResponderAsync(id, request.Respuesta, userId);

            await _hubContext.Clients.Group($"user_{mensaje.RemitenteId}")
                .SendAsync("RecibirNotificacion", new
                {
                    Tipo = "SolicitudConsulta",
                    Mensaje = $"El veterinario respondió a tu consulta",
                    ReferenciaId = mensaje.Id
                });

            return Ok(mensaje);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al responder mensaje {Id}", id);
            return StatusCode(500, "Error al responder mensaje");
        }
    }
}
