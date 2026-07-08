using Veterinaria.Application.DTOs.Mascota;
namespace Veterinaria.Client.Interface;
public interface IMascotaServiceApi
{
    Task<List<MascotaDto>> GetAllAsync();
    Task<MascotaDto?> GetByIdAsync(int id);
    Task<MascotaDto?> CreateAsync(MascotaDto mascotaDto);
    Task<bool> UpdateAsync(int id, MascotaDto mascotaDto);
    Task<bool> DeleteAsync(int id);
    Task<List<MascotaDto>> GetByClienteAsync(int clienteId);
}