using Veterinaria.Application.DTOs.Mascota;

namespace Veterinaria.Application.Interface;


public interface IMascotaService
{
    Task<IEnumerable<MascotaDto>> GetAllMascotasAsync();
    Task<MascotaDto?> GetMascotaByIdAsync(int id);
    Task<MascotaDto> CreateMascotaAsync(MascotaDto mascotaDto);
    Task UpdateMascotaAsync(int id, MascotaDto mascotaDto);
    Task DeleteMascotaAsync(int id);
    Task<IEnumerable<MascotaDto>> GetMascotasByClienteAsync(int clienteId);
}