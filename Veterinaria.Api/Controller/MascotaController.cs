using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Veterinaria.API.Hubs;
using Veterinaria.API.Security;
using Veterinaria.Application.DTOs.Mascota;
using Veterinaria.Application.Interface;
using Veterinaria.Domain.Enums;
using Veterinaria.Domain.Repositories;

namespace Veterinaria.API.Controllers;

[ApiController]
[Authorize]
[Route("api/mascotas")]
public class MascotasController : ControllerBase
{
    private readonly IMascotaService _mascotaService;
    private readonly IClienteRepository _clienteRepository;
    private readonly INotificacionService _notificacionService;
    private readonly IHubContext<NotificationHub> _hubContext;
    private readonly ILogger<MascotasController> _logger;
    private readonly CurrentUserAccess _access;

    public MascotasController(IMascotaService mascotaService, IClienteRepository clienteRepository,
        INotificacionService notificacionService, IHubContext<NotificationHub> hubContext,
        ILogger<MascotasController> logger, CurrentUserAccess access)
    {
        _mascotaService = mascotaService;
        _clienteRepository = clienteRepository;
        _notificacionService = notificacionService;
        _hubContext = hubContext;
        _logger = logger;
        _access = access;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MascotaDto>>> GetAll()
    {
        try
        {
            var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (role == "Cliente")
            {
                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
                    return Unauthorized();

                var cliente = await _clienteRepository.GetByUserIdAsync(userId);
                if (cliente == null) return Ok(new List<MascotaDto>());

                var mascotas = await _mascotaService.GetMascotasByClienteAsync(cliente.Id);
                return Ok(mascotas);
            }

            var todas = await _mascotaService.GetAllMascotasAsync();
            return Ok(todas);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener mascotas");
            return StatusCode(500, "Error interno del servidor");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MascotaDto>> GetById(int id)
    {
        try
        {
            var mascota = await _mascotaService.GetMascotaByIdAsync(id);
            if (mascota == null)
                return NotFound($"No se encontró la mascota con ID {id}");

            // Un cliente solo puede ver sus propias mascotas; el personal ve todas.
            if (!await _access.CanAccessClienteAsync(mascota.ClienteId))
                return Forbid();

            return Ok(mascota);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener mascota con ID {Id}", id);
            return StatusCode(500, "Error interno del servidor");
        }
    }

    [HttpPost("crear")]
    [Authorize(Roles = "Cliente")]
    public async Task<ActionResult<MascotaDto>> Create(MascotaDto mascotaDto)
    {
        try
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
                return Unauthorized("Usuario no autenticado");

            var cliente = await _clienteRepository.GetByUserIdAsync(userId);
            if (cliente == null)
                return BadRequest("No tienes un perfil de cliente. Contacta al administrador.");

            mascotaDto.ClienteId = cliente.Id;

            var mascotaCreada = await _mascotaService.CreateMascotaAsync(mascotaDto);
            return CreatedAtAction(nameof(GetById), new { id = mascotaCreada.Id }, mascotaCreada);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear mascota: {Nombre}", mascotaDto.Nombre);
            return StatusCode(500, "Error interno del servidor");
        }
    }

    [HttpPut("actualizar/{id}")]
    [Authorize(Roles = "Veterinario,Cliente")]
    public async Task<IActionResult> Update(int id, MascotaDto mascotaDto)
    {
        try
        {
            var mascotaExistente = await _mascotaService.GetMascotaByIdAsync(id);
            if (mascotaExistente == null)
                return NotFound($"No se encontró la mascota con ID {id}");

            // El cliente solo edita sus mascotas; los veterinarios pueden editar las que atienden.
            if (!_access.IsStaff)
            {
                var clienteActual = await _access.GetClienteAsync();
                if (clienteActual == null || clienteActual.Id != mascotaExistente.ClienteId)
                    return Forbid();

                // Tampoco puede "regalar" la mascota a otro cliente desde el cuerpo de la petición.
                mascotaDto.ClienteId = clienteActual.Id;
            }

            await _mascotaService.UpdateMascotaAsync(id, mascotaDto);

            var cliente = await _clienteRepository.GetByIdAsync(mascotaExistente.ClienteId);
            if (cliente?.UserId != null)
            {
                var notificacion = await _notificacionService.CreateAsync(
                    cliente.UserId,
                    TipoNotificacion.MascotaEditada,
                    $"Tu mascota {mascotaExistente.Nombre} ha sido editada por un veterinario.",
                    id
                );
                await _hubContext.Clients.Group($"user_{cliente.UserId}").SendAsync("RecibirNotificacion", notificacion);
            }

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
            _logger.LogError(ex, "Error al actualizar mascota ID {Id}", id);
            return StatusCode(500, "Error interno del servidor");
        }
    }

    [HttpDelete("delete/{id}")]
    [Authorize(Roles = "Veterinario,Administrador")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _mascotaService.DeleteMascotaAsync(id);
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
            _logger.LogError(ex, "Error al eliminar mascota ID {Id}", id);
            return StatusCode(500, "Error interno del servidor");
        }
    }

    [HttpGet("cliente/{clienteId}")]
    public async Task<ActionResult<IEnumerable<MascotaDto>>> GetByCliente(int clienteId)
    {
        try
        {
            // Un cliente solo puede listar las mascotas de su propio perfil.
            if (!await _access.CanAccessClienteAsync(clienteId))
                return Forbid();

            var mascotas = await _mascotaService.GetMascotasByClienteAsync(clienteId);
            return Ok(mascotas);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener mascotas del cliente {ClienteId}", clienteId);
            return StatusCode(500, "Error interno del servidor");
        }
    }
}
