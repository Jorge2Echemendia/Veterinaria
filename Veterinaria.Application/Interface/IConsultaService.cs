using Veterinaria.Application.DTOs;
using Veterinaria.Application.DTOs.Consulta;

namespace Veterinaria.Application.Interfaces;

public interface IConsultaService
{
    Task<IEnumerable<ConsultaDto>> GetAllConsultasAsync();
    Task<ConsultaDto?> GetConsultaByIdAsync(int id);
    Task<IEnumerable<ConsultaDto>> GetConsultasByMascotaAsync(int mascotaId);
    Task<IEnumerable<ConsultaDto>> GetConsultasByMascotaIdsAsync(List<int> mascotaIds);
    Task<IEnumerable<ConsultaDto>> GetConsultasByVeterinarioAsync(int veterinarioId);
    Task<IEnumerable<ConsultaDto>> GetConsultasByTipoConsultaAsync(int tipoConsultaId);
    Task<ConsultaDto> CreateConsultaAsync(ConsultaDto consultaDto);
    Task UpdateConsultaAsync(ConsultaDto consultaDto);
    Task DeleteConsultaAsync(int id);
}