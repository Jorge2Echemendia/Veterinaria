using AutoMapper;
using Veterinaria.Application.DTOs.PesoHistorial;
using Veterinaria.Application.Interface;
using Veterinaria.Domain.Entities;
using Veterinaria.Domain.Interface;

namespace Veterinaria.Application.Services;

public class PesoHistorialService : IPesoHistorialService
{
    private readonly IPesoHistorialInterface _pesoRepository;
    private readonly IMapper _mapper;

    public PesoHistorialService(IPesoHistorialInterface pesoRepository, IMapper mapper)
    {
        _pesoRepository = pesoRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<PesoHistorialDto>> GetByMascotaIdAsync(int mascotaId)
    {
        var pesos = await _pesoRepository.GetByMascotaIdAsync(mascotaId);
        return _mapper.Map<IEnumerable<PesoHistorialDto>>(pesos);
    }

    public async Task<PesoHistorialDto> CreateAsync(CrearPesoDto dto)
    {
        var peso = new PesoHistorial
        {
            MascotaId = dto.MascotaId,
            Peso = dto.Peso,
            Fecha = dto.Fecha ?? DateTime.UtcNow,
            Notas = dto.Notas
        };
        await _pesoRepository.AddAsync(peso);
        return _mapper.Map<PesoHistorialDto>(peso);
    }

    public async Task DeleteAsync(int id)
    {
        await _pesoRepository.DeleteAsync(id);
    }
}
