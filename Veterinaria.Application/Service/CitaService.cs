using AutoMapper;
using Veterinaria.Application.DTOs.Cita;
using Veterinaria.Application.Interface;
using Veterinaria.Domain.Entities;
using Veterinaria.Domain.Interface;

namespace Veterinaria.Application.Services;

public class CitaService : ICitaService
{
    private readonly ICitaInterface _citaRepository;
    private readonly IMapper _mapper;

    public CitaService(ICitaInterface citaRepository, IMapper mapper)
    {
        _citaRepository = citaRepository;
        _mapper = mapper;
    }

    public async Task<CitaDto> SolicitarAsync(SolicitarCitaDto dto)
    {
        var conflictos = await _citaRepository.GetConflictosAsync(dto.VeterinarioId, dto.FechaSolicitada, dto.HoraInicio, dto.HoraFin);
        if (conflictos.Any())
            throw new ApplicationException("El veterinario no está disponible en ese horario");

        var cita = new Cita
        {
            MascotaId = dto.MascotaId,
            VeterinarioId = dto.VeterinarioId,
            ClienteId = dto.ClienteId,
            FechaSolicitada = dto.FechaSolicitada,
            HoraInicio = dto.HoraInicio,
            HoraFin = dto.HoraFin,
            Motivo = dto.Motivo,
            Estado = "Pendiente"
        };

        await _citaRepository.AddAsync(cita);
        var result = await _citaRepository.GetByIdAsync(cita.Id);
        return _mapper.Map<CitaDto>(result);
    }

    public async Task<CitaDto> ConfirmarAsync(int id)
    {
        var cita = await _citaRepository.GetByIdAsync(id) ?? throw new KeyNotFoundException("Cita no encontrada");
        if (cita.Estado != "Pendiente")
            throw new ApplicationException("Solo citas pendientes pueden confirmarse");
        cita.Estado = "Confirmada";
        await _citaRepository.UpdateAsync(cita);
        return _mapper.Map<CitaDto>(cita);
    }

    public async Task<CitaDto> RechazarAsync(int id)
    {
        var cita = await _citaRepository.GetByIdAsync(id) ?? throw new KeyNotFoundException("Cita no encontrada");
        if (cita.Estado != "Pendiente")
            throw new ApplicationException("Solo citas pendientes pueden rechazarse");
        cita.Estado = "Rechazada";
        await _citaRepository.UpdateAsync(cita);
        return _mapper.Map<CitaDto>(cita);
    }

    public async Task<CitaDto> CancelarAsync(int id)
    {
        var cita = await _citaRepository.GetByIdAsync(id) ?? throw new KeyNotFoundException("Cita no encontrada");
        if (cita.Estado == "Completada" || cita.Estado == "Cancelada")
            throw new ApplicationException("No se puede cancelar esta cita");
        cita.Estado = "Cancelada";
        await _citaRepository.UpdateAsync(cita);
        return _mapper.Map<CitaDto>(cita);
    }

    public async Task<IEnumerable<CitaDto>> GetByClienteIdAsync(int clienteId)
    {
        var citas = await _citaRepository.GetByClienteIdAsync(clienteId);
        return _mapper.Map<IEnumerable<CitaDto>>(citas);
    }

    public async Task<IEnumerable<CitaDto>> GetByVeterinarioIdAsync(int veterinarioId)
    {
        var citas = await _citaRepository.GetByVeterinarioIdAsync(veterinarioId);
        return _mapper.Map<IEnumerable<CitaDto>>(citas);
    }

    public async Task<IEnumerable<CitaDto>> GetPendientesByVeterinarioIdAsync(int veterinarioId)
    {
        var citas = await _citaRepository.GetPendientesByVeterinarioIdAsync(veterinarioId);
        return _mapper.Map<IEnumerable<CitaDto>>(citas);
    }
}
