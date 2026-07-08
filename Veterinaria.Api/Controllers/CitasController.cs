using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Veterinaria.API.Hubs;
using Veterinaria.Application.DTOs.Cita;
using Veterinaria.Application.Interface;
using Veterinaria.Domain.Enums;
using Veterinaria.Domain.Interface;
using Veterinaria.Domain.Repositories;

namespace Veterinaria.API.Controllers;

[Route("api/citas")]
[ApiController]
[Authorize]
public class CitasController : ControllerBase
{
    private readonly ICitaService _citaService;
    private readonly INotificacionService _notificacionService;
    private readonly IHubContext<NotificationHub> _hubContext;
    private readonly IVeterinarioInterface _veterinarioRepository;
    private readonly IClienteRepository _clienteRepository;
    private readonly IUsersInterface _userRepository;

    public CitasController(ICitaService citaService, INotificacionService notificacionService,
        IHubContext<NotificationHub> hubContext, IVeterinarioInterface veterinarioRepository,
        IClienteRepository clienteRepository, IUsersInterface userRepository)
    {
        _citaService = citaService;
        _notificacionService = notificacionService;
        _hubContext = hubContext;
        _veterinarioRepository = veterinarioRepository;
        _clienteRepository = clienteRepository;
        _userRepository = userRepository;
    }

    [HttpPost]
    [Authorize(Roles = "Cliente")]
    public async Task<ActionResult> Solicitar([FromBody] SolicitarCitaDto dto)
    {
        try
        {
            var cita = await _citaService.SolicitarAsync(dto);
            var vet = await _veterinarioRepository.GetByIdAsync(dto.VeterinarioId);
            if (vet?.UserId != null)
            {
                var msg = $"Nueva solicitud de cita para {cita.MascotaNombre} el {cita.FechaSolicitada:dd/MM}";
                await _notificacionService.CreateAsync(vet.UserId, TipoNotificacion.CitaSolicitada, msg, cita.Id);
                await _hubContext.Clients.Group($"user_{vet.UserId}").SendAsync("ReceiveNotification", msg);
            }
            return Ok(cita);
        }
        catch (ApplicationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("cliente")]
    [Authorize(Roles = "Cliente")]
    public async Task<ActionResult> GetMisCitas()
    {
        var clienteId = ObtenerClienteId();
        if (clienteId == null) return Unauthorized();
        var citas = await _citaService.GetByClienteIdAsync(clienteId.Value);
        return Ok(citas);
    }

    [HttpGet("veterinario")]
    [Authorize(Roles = "Veterinario")]
    public async Task<ActionResult> GetMisCitasVet()
    {
        var vetId = ObtenerVeterinarioId();
        if (vetId == null) return Unauthorized();
        var citas = await _citaService.GetByVeterinarioIdAsync(vetId.Value);
        return Ok(citas);
    }

    [HttpGet("pendientes")]
    [Authorize(Roles = "Veterinario")]
    public async Task<ActionResult> GetPendientes()
    {
        var vetId = ObtenerVeterinarioId();
        if (vetId == null) return Unauthorized();
        var citas = await _citaService.GetPendientesByVeterinarioIdAsync(vetId.Value);
        return Ok(citas);
    }

    [HttpPut("{id}/confirmar")]
    [Authorize(Roles = "Veterinario")]
    public async Task<ActionResult> Confirmar(int id)
    {
        try
        {
            var cita = await _citaService.ConfirmarAsync(id);
            var msg = $"Cita confirmada para {cita.MascotaNombre} el {cita.FechaSolicitada:dd/MM}";
            var user = await ObtenerUserDeCliente(cita.ClienteId);
            if (user != null)
            {
                await _notificacionService.CreateAsync(user.Id, TipoNotificacion.CitaConfirmada, msg, id);
                await _hubContext.Clients.Group($"user_{user.Id}").SendAsync("ReceiveNotification", msg);
            }
            return Ok(cita);
        }
        catch (Exception ex) when (ex is KeyNotFoundException || ex is ApplicationException)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}/rechazar")]
    [Authorize(Roles = "Veterinario")]
    public async Task<ActionResult> Rechazar(int id)
    {
        try
        {
            var cita = await _citaService.RechazarAsync(id);
            var msg = $"Cita rechazada para {cita.MascotaNombre}";
            var user = await ObtenerUserDeCliente(cita.ClienteId);
            if (user != null)
            {
                await _notificacionService.CreateAsync(user.Id, TipoNotificacion.CitaRechazada, msg, id);
                await _hubContext.Clients.Group($"user_{user.Id}").SendAsync("ReceiveNotification", msg);
            }
            return Ok(cita);
        }
        catch (Exception ex) when (ex is KeyNotFoundException || ex is ApplicationException)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}/cancelar")]
    [Authorize(Roles = "Cliente")]
    public async Task<ActionResult> Cancelar(int id)
    {
        try
        {
            var cita = await _citaService.CancelarAsync(id);
            return Ok(cita);
        }
        catch (Exception ex) when (ex is KeyNotFoundException || ex is ApplicationException)
        {
            return BadRequest(ex.Message);
        }
    }

    private async Task<Domain.Entities.User?> ObtenerUserDeCliente(int clienteId)
    {
        var cliente = await _clienteRepository.GetByIdAsync(clienteId);
        return cliente?.UserId != null ? await _userRepository.GetByIdAsync(cliente.UserId) : null;
    }

    private int? ObtenerClienteId()
    {
        var claim = User.FindFirst("ClienteId");
        return claim != null ? int.Parse(claim.Value) : null;
    }

    private int? ObtenerVeterinarioId()
    {
        var claim = User.FindFirst("VeterinarioId");
        return claim != null ? int.Parse(claim.Value) : null;
    }
}
