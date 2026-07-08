using Veterinaria.Application.DTOs.Medicamento;

namespace Veterinaria.Application.Interface;

public interface IMedicamentoService
{
    Task<IEnumerable<MedicamentoDto>> GetByConsultaIdAsync(int consultaId);
    Task<MedicamentoDto> CreateAsync(CrearMedicamentoDto dto);
    Task DeleteAsync(int id);
}
