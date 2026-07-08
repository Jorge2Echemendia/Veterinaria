using AutoMapper;
using Microsoft.Extensions.Logging;
using Veterinaria.Application.DTOs.Mensaje;
using Veterinaria.Application.Interface;
using Veterinaria.Domain.Entities;
using Veterinaria.Domain.Enums;
using Veterinaria.Domain.Interface;

namespace Veterinaria.Application.Services;

public class MensajeService : IMensajeService
{
    private readonly IMensajeInterface _mensajeRepository;
    private readonly INotificacionInterface _notificacionRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<MensajeService> _logger;

    public MensajeService(IMensajeInterface mensajeRepository, INotificacionInterface notificacionRepository,
        IMapper mapper, ILogger<MensajeService> logger)
    {
        _mensajeRepository = mensajeRepository;
        _notificacionRepository = notificacionRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<IEnumerable<MensajeDto>> GetMensajesClienteAsync(int userId)
    {
        var mensajes = await _mensajeRepository.GetByRemitenteAsync(userId);
        return _mapper.Map<IEnumerable<MensajeDto>>(mensajes);
    }

    public async Task<IEnumerable<MensajeDto>> GetMensajesVeterinarioAsync(int veterinarioUserId)
    {
        var mensajes = await _mensajeRepository.GetConversacionesVeterinarioAsync(veterinarioUserId);
        return _mapper.Map<IEnumerable<MensajeDto>>(mensajes);
    }

    public async Task<MensajeDto?> GetByIdAsync(int id)
    {
        var mensaje = await _mensajeRepository.GetByIdAsync(id);
        return mensaje == null ? null : _mapper.Map<MensajeDto>(mensaje);
    }

    public async Task<MensajeDto> EnviarAsync(EnviarMensajeRequest request, int remitenteId)
    {
        var mensaje = new Mensaje
        {
            RemitenteId = remitenteId,
            DestinatarioId = request.DestinatarioId,
            VeterinarioId = request.VeterinarioId,
            TipoConsulta = request.TipoConsulta,
            MensajeTexto = request.MensajeTexto,
            FechaEnvio = DateTime.UtcNow,
            Respondido = false
        };

        await _mensajeRepository.AddAsync(mensaje);

        var notificacion = new Notificacion
        {
            UsuarioId = request.DestinatarioId,
            Tipo = TipoNotificacion.SolicitudConsulta,
            Mensaje = request.MensajeTexto,
            ReferenciaId = mensaje.Id,
            Leida = false,
            FechaCreacion = DateTime.UtcNow
        };
        await _notificacionRepository.AddAsync(notificacion);

        var result = await _mensajeRepository.GetByIdAsync(mensaje.Id);
        return _mapper.Map<MensajeDto>(result);
    }

    public async Task<MensajeDto> ResponderAsync(int id, string respuesta, int veterinarioUserId)
    {
        var mensaje = await _mensajeRepository.GetByIdAsync(id);
        if (mensaje == null)
            throw new KeyNotFoundException($"Mensaje con ID {id} no encontrado");

        mensaje.Respuesta = respuesta;
        mensaje.FechaRespuesta = DateTime.UtcNow;
        mensaje.Respondido = true;

        await _mensajeRepository.UpdateAsync(mensaje);

        var notificacion = new Notificacion
        {
            UsuarioId = mensaje.RemitenteId,
            Tipo = TipoNotificacion.SolicitudConsulta,
            Mensaje = $"El veterinario respondió a tu consulta: {respuesta}",
            ReferenciaId = mensaje.Id,
            Leida = false,
            FechaCreacion = DateTime.UtcNow
        };
        await _notificacionRepository.AddAsync(notificacion);

        var result = await _mensajeRepository.GetByIdAsync(mensaje.Id);
        return _mapper.Map<MensajeDto>(result);
    }
}
