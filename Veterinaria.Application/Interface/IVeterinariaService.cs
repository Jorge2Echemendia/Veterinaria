
using Veterinaria.Application.DTOs.Veterinaria;
namespace Veterinaria.Application.Interface;

public interface IVeterinariaService
{
    Task<VeterinariaDtos?> GetByIdVeterinariaAsync(int id);
    Task<VeterinariaDtos?> GetByUserIdVeterinariaAsync(int userId);
    Task<IEnumerable<VeterinariaDtos>> GetAllVeterinariaAsync();
    Task<VeterinariaDtos> AddVeterinariaAsync(VeterinariaDtos veterinario);
    Task UpdateVeterinariaAsync(VeterinariaDtos veterinario);
    Task DeleteVeterinariaAsync(int id);
    Task<bool> ExistsVeterinariaAsync(int id);
}