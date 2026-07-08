using AutoMapper;
using Veterinaria.Application.DTOs.Vacuna;
using Veterinaria.Application.Interface;
using Veterinaria.Domain.Entities;
using Veterinaria.Domain.Interface;

namespace Veterinaria.Application.Services;

public class VacunaService : IVacunaService
{
    private readonly IVacunaInterface _vacunaRepository;
    private readonly IMapper _mapper;

    public VacunaService(IVacunaInterface vacunaRepository, IMapper mapper)
    {
        _vacunaRepository = vacunaRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<VacunaDto>> GetByMascotaIdAsync(int mascotaId)
    {
        var vacs = await _vacunaRepository.GetByMascotaIdAsync(mascotaId);
        return _mapper.Map<IEnumerable<VacunaDto>>(vacs);
    }

    public async Task<VacunaDto> CreateAsync(CrearVacunaDto dto)
    {
        var vac = new Vacuna
        {
            MascotaId = dto.MascotaId,
            Nombre = dto.Nombre,
            FechaAplicacion = dto.FechaAplicacion,
            FechaProxima = dto.FechaProxima,
            Lote = dto.Lote,
            Veterinario = dto.Veterinario
        };
        await _vacunaRepository.AddAsync(vac);
        return _mapper.Map<VacunaDto>(vac);
    }

    public async Task DeleteAsync(int id)
    {
        await _vacunaRepository.DeleteAsync(id);
    }
}
