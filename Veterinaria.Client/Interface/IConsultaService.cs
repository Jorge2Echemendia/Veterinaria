using Veterinaria.Application.DTOs.Consulta;
namespace Veterinaria.Client.Interface;
public interface IConsultaServiceApi
{
    Task<List<ConsultaDto>> GetAllAsync();
    Task<ConsultaDto?> GetByIdAsync(int id);
    Task<List<ConsultaDto>> GetByMascotaAsync(int mascotaId);
    Task<List<ConsultaDto>> GetByVeterinarioAsync(int veterinarioId);
    Task<ConsultaDto?> CreateAsync(ConsultaDto consultaDto);
    Task<bool> UpdateAsync(int id, ConsultaDto consultaDto);
    Task<bool> DeleteAsync(int id);
}