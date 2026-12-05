using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Veterinaria.API.Hubs;
using Veterinaria.API.Security;
using Veterinaria.Application.DTOs.Consulta;
using Veterinaria.Application.Interfaces;
using Veterinaria.Application.Interface;
using Veterinaria.Domain.Enums;
using Veterinaria.Domain.Repositories;
using Veterinaria.Domain.Interface;

namespace Veterinaria.API.Controllers;

[Route("api/consultas")]
[ApiController]
[Authorize]
public class ConsultasController : ControllerBase
{
    private readonly IConsultaService _consultaService;
    private readonly IVeterinarioInterface _veterinarioRepository;
    private readonly IClienteRepository _clienteRepository;
    private readonly IMascotaInterface _mascotaRepository;
    private readonly INotificacionService _notificacionService;
    private readonly IHubContext<NotificationHub> _hubContext;
    private readonly ILogger<ConsultasController> _logger;
    private readonly CurrentUserAccess _access;

    public ConsultasController(IConsultaService consultaService, IVeterinarioInterface veterinarioRepository,
        IClienteRepository clienteRepository, IMascotaInterface mascotaRepository,
        INotificacionService notificacionService, IHubContext<NotificationHub> hubContext,
        ILogger<ConsultasController> logger, CurrentUserAccess access)
    {
        _consultaService = consultaService;
        _veterinarioRepository = veterinarioRepository;
        _clienteRepository = clienteRepository;
        _mascotaRepository = mascotaRepository;
        _notificacionService = notificacionService;
        _hubContext = hubContext;
        _logger = logger;
        _access = access;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ConsultaDto>>> GetAll()
    {
        try
        {
            var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
                return Unauthorized();

            if (role == "Cliente")
            {
                var cliente = await _clienteRepository.GetByUserIdAsync(userId);
                if (cliente == null) return Ok(new List<ConsultaDto>());

                var mascotas = await _mascotaRepository.GetByClient(cliente.Id);
                var mascotaIds = mascotas.Select(m => m.Id).ToList();
                if (!mascotaIds.Any()) return Ok(new List<ConsultaDto>());

                var consultas = await _consultaService.GetConsultasByMascotaIdsAsync(mascotaIds);
                return Ok(consultas);
            }

            if (role == "Veterinario")
            {
                var veterinario = await _veterinarioRepository.GetByUserIdAsync(userId);
                if (veterinario == null) return Ok(new List<ConsultaDto>());

                var consultas = await _consultaService.GetConsultasByVeterinarioAsync(veterinario.Id);
                return Ok(consultas);
            }

            var todas = await _consultaService.GetAllConsultasAsync();
            return Ok(todas);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener consultas");
            return StatusCode(500, "Error interno del servidor");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ConsultaDto>> GetById(int id)
    {
        try
        {
            var consulta = await _consultaService.GetConsultaByIdAsync(id);
            if (consulta == null)
                return NotFound($"No se encontró la consulta con ID {id}");

            // Un cliente solo ve las consultas de sus mascotas; el personal ve todas.
            if (!await _access.CanAccessMascotaAsync(consulta.MascotaId))
                return Forbid();

            return Ok(consulta);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener consulta con ID {Id}", id);
            return StatusCode(500, "Error interno del servidor");
        }
    }

    [HttpGet("mascota/{mascotaId}")]
    public async Task<ActionResult<IEnumerable<ConsultaDto>>> GetByMascota(int mascotaId)
    {
        try
        {
            if (!await _access.CanAccessMascotaAsync(mascotaId))
                return Forbid();

            var consultas = await _consultaService.GetConsultasByMascotaAsync(mascotaId);
            return Ok(consultas);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener consultas de la mascota {MascotaId}", mascotaId);
            return StatusCode(500, "Error interno del servidor");
        }
    }

    [HttpGet("veterinario/{veterinarioId}")]
    [Authorize(Roles = "Veterinario,Administrador")]
    public async Task<ActionResult<IEnumerable<ConsultaDto>>> GetByVeterinario(int veterinarioId)
    {
        try
        {
            // Un veterinario solo consulta su propia agenda; el administrador ve todo.
            if (!await _access.CanManageVeterinarioAsync(veterinarioId))
                return Forbid();

            var consultas = await _consultaService.GetConsultasByVeterinarioAsync(veterinarioId);
            return Ok(consultas);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener consultas del veterinario {VeterinarioId}", veterinarioId);
            return StatusCode(500, "Error interno del servidor");
        }
    }

    [HttpGet("tipo/{tipoConsultaId}")]
    [Authorize(Roles = "Veterinario,Administrador")]
    public async Task<ActionResult<IEnumerable<ConsultaDto>>> GetByTipoConsulta(int tipoConsultaId)
    {
        try
        {
            var consultas = await _consultaService.GetConsultasByTipoConsultaAsync(tipoConsultaId);
            return Ok(consultas);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener consultas del tipo {TipoConsultaId}", tipoConsultaId);
            return StatusCode(500, "Error interno del servidor");
        }
    }

    [HttpPost("crear")]
    [Authorize(Roles = "Veterinario")]
    public async Task<ActionResult<ConsultaDto>> Create(ConsultaDto crearConsultaDto)
    {
        try
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
                return Unauthorized("Usuario no autenticado");

            var veterinario = await _veterinarioRepository.GetByUserIdAsync(userId);
            if (veterinario == null)
                return BadRequest("No tienes un perfil de veterinario. Contacta al administrador.");

            crearConsultaDto.VeterinarioId = veterinario.Id;

            var consultaCreada = await _consultaService.CreateConsultaAsync(crearConsultaDto);

            var mascota = await _mascotaRepository.GetByIdAsync(crearConsultaDto.MascotaId);
            if (mascota?.Cliente?.UserId != null)
            {
                var notif = await _notificacionService.CreateAsync(
                    mascota.Cliente.UserId,
                    TipoNotificacion.ConsultaCreada,
                    $"Se ha creado una nueva consulta para tu mascota {mascota.Nombre}.",
                    consultaCreada.Id
                );
                await _hubContext.Clients.Group($"user_{mascota.Cliente.UserId}").SendAsync("RecibirNotificacion", notif);
            }

            return CreatedAtAction(nameof(GetById), new { id = consultaCreada.Id }, consultaCreada);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear consulta");
            return StatusCode(500, "Error interno del servidor");
        }
    }

    [HttpPut("actualizar/{id}")]
    [Authorize(Roles = "Veterinario,Administrador")]
    public async Task<IActionResult> Update(int id, ConsultaDto consultaDto)
    {
        try
        {
            consultaDto.Id = id;
            var consultaExistente = await _consultaService.GetConsultaByIdAsync(id);
            if (consultaExistente == null)
                return NotFound($"No se encontró la consulta con ID {id}");

            // Solo el veterinario autor de la consulta (o un administrador) puede editarla.
            if (!await _access.CanManageVeterinarioAsync(consultaExistente.VeterinarioId))
                return Forbid();

            await _consultaService.UpdateConsultaAsync(consultaDto);

            var mascota = await _mascotaRepository.GetByIdAsync(consultaExistente.MascotaId);
            if (mascota?.Cliente?.UserId != null)
            {
                var notif = await _notificacionService.CreateAsync(
                    mascota.Cliente.UserId,
                    TipoNotificacion.ConsultaEditada,
                    $"La consulta de tu mascota {mascota.Nombre} ha sido actualizada.",
                    id
                );
                await _hubContext.Clients.Group($"user_{mascota.Cliente.UserId}").SendAsync("RecibirNotificacion", notif);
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
            _logger.LogError(ex, "Error al actualizar consulta ID {Id}", consultaDto.Id);
            return StatusCode(500, "Error interno del servidor");
        }
    }

    [HttpDelete("delete/{id}")]
    [Authorize(Roles = "Veterinario,Administrador")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var consultaExistente = await _consultaService.GetConsultaByIdAsync(id);
            if (consultaExistente == null)
                return NotFound($"No se encontró la consulta con ID {id}");

            // Solo el veterinario autor de la consulta (o un administrador) puede eliminarla.
            if (!await _access.CanManageVeterinarioAsync(consultaExistente.VeterinarioId))
                return Forbid();

            await _consultaService.DeleteConsultaAsync(id);

            var mascota = await _mascotaRepository.GetByIdAsync(consultaExistente.MascotaId);
            if (mascota?.Cliente?.UserId != null)
            {
                var notif = await _notificacionService.CreateAsync(
                    mascota.Cliente.UserId,
                    TipoNotificacion.ConsultaEliminada,
                    $"La consulta de tu mascota {mascota.Nombre} ha sido eliminada.",
                    id
                );
                await _hubContext.Clients.Group($"user_{mascota.Cliente.UserId}").SendAsync("RecibirNotificacion", notif);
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
            _logger.LogError(ex, "Error al eliminar consulta ID {Id}", id);
            return StatusCode(500, "Error interno del servidor");
        }
    }
}
