using AutoMapper;
using Microsoft.Extensions.Logging;
using Veterinaria.Application.DTOs.Notificacion;
using Veterinaria.Application.Interface;
using Veterinaria.Domain.Entities;
using Veterinaria.Domain.Enums;
using Veterinaria.Domain.Interface;

namespace Veterinaria.Application.Services;

public class NotificacionService : INotificacionService
{
    private readonly INotificacionInterface _notificacionRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<NotificacionService> _logger;

    public NotificacionService(INotificacionInterface notificacionRepository, IMapper mapper, ILogger<NotificacionService> logger)
    {
        _notificacionRepository = notificacionRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<IEnumerable<NotificacionDto>> GetByUsuarioAsync(int usuarioId)
    {
        var notificaciones = await _notificacionRepository.GetByUsuarioIdAsync(usuarioId);
        return _mapper.Map<IEnumerable<NotificacionDto>>(notificaciones);
    }

    public async Task<IEnumerable<NotificacionDto>> GetNoLeidasAsync(int usuarioId)
    {
        var notificaciones = await _notificacionRepository.GetNoLeidasByUsuarioIdAsync(usuarioId);
        return _mapper.Map<IEnumerable<NotificacionDto>>(notificaciones);
    }

    public async Task<NotificacionDto> CreateAsync(int usuarioId, TipoNotificacion tipo, string mensaje, int referenciaId)
    {
        var notificacion = new Notificacion
        {
            UsuarioId = usuarioId,
            Tipo = tipo,
            Mensaje = mensaje,
            ReferenciaId = referenciaId,
            Leida = false,
            FechaCreacion = DateTime.UtcNow
        };

        await _notificacionRepository.AddAsync(notificacion);
        return _mapper.Map<NotificacionDto>(notificacion);
    }

    public async Task MarkAsLeidaAsync(int id)
    {
        await _notificacionRepository.MarkAsLeidaAsync(id);
    }

    public async Task<int> CountNoLeidasAsync(int usuarioId)
    {
        return await _notificacionRepository.CountNoLeidasAsync(usuarioId);
    }
}
