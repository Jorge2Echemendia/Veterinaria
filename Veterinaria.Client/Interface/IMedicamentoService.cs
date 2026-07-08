using Veterinaria.Application.DTOs.Medicamento;

namespace Veterinaria.Client.Interface;

public interface IMedicamentoServiceApi
{
    Task<List<MedicamentoDto>> GetByConsultaIdAsync(int consultaId);
    Task<MedicamentoDto?> CreateAsync(CrearMedicamentoDto dto);
    Task<bool> DeleteAsync(int id);
}
