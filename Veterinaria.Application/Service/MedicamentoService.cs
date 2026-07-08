using AutoMapper;
using Veterinaria.Application.DTOs.Medicamento;
using Veterinaria.Application.Interface;
using Veterinaria.Domain.Entities;
using Veterinaria.Domain.Interface;

namespace Veterinaria.Application.Services;

public class MedicamentoService : IMedicamentoService
{
    private readonly IMedicamentoInterface _medicamentoRepository;
    private readonly IMapper _mapper;

    public MedicamentoService(IMedicamentoInterface medicamentoRepository, IMapper mapper)
    {
        _medicamentoRepository = medicamentoRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<MedicamentoDto>> GetByConsultaIdAsync(int consultaId)
    {
        var meds = await _medicamentoRepository.GetByConsultaIdAsync(consultaId);
        return _mapper.Map<IEnumerable<MedicamentoDto>>(meds);
    }

    public async Task<MedicamentoDto> CreateAsync(CrearMedicamentoDto dto)
    {
        var med = new Medicamento
        {
            ConsultaId = dto.ConsultaId,
            Nombre = dto.Nombre,
            Dosis = dto.Dosis,
            Frecuencia = dto.Frecuencia,
            Duracion = dto.Duracion,
            Instrucciones = dto.Instrucciones
        };
        await _medicamentoRepository.AddAsync(med);
        return _mapper.Map<MedicamentoDto>(med);
    }

    public async Task DeleteAsync(int id)
    {
        await _medicamentoRepository.DeleteAsync(id);
    }
}
