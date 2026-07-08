using AutoMapper;
using Microsoft.Extensions.Logging;
using Veterinaria.Application.DTOs.HistorialMedico;
using Veterinaria.Application.Interface;
using Veterinaria.Domain.Entities;
using Veterinaria.Domain.Interface;

namespace Veterinaria.Application.Services;

public class HistorialMedicoService : IHistorialMedicoService
{
    private readonly IHistorialMedicoInterface _historialRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<HistorialMedicoService> _logger;

    public HistorialMedicoService(IHistorialMedicoInterface historialRepository, IMapper mapper, ILogger<HistorialMedicoService> logger)
    {
        _historialRepository = historialRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<IEnumerable<HistorialMedicoDto>> GetByMascotaAsync(int mascotaId)
    {
        var registros = await _historialRepository.GetByMascotaIdAsync(mascotaId);
        return _mapper.Map<IEnumerable<HistorialMedicoDto>>(registros);
    }

    public async Task<HistorialMedicoDto> AddAsync(int mascotaId, string tipo, string descripcion, string archivoUrl)
    {
        var historial = new HistorialMedico
        {
            MascotaId = mascotaId,
            Tipo = tipo,
            Descripcion = descripcion,
            ArchivoUrl = archivoUrl,
            Fecha = DateTime.UtcNow
        };

        await _historialRepository.AddAsync(historial);

        var result = await _historialRepository.GetByIdAsync(historial.Id);
        return _mapper.Map<HistorialMedicoDto>(result);
    }

    public async Task DeleteAsync(int id)
    {
        await _historialRepository.DeleteAsync(id);
    }
}
