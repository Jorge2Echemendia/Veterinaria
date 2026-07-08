using Veterinaria.Application.DTOs.Veterinaria;
namespace Veterinaria.Client.Interface;

public interface IVeterinariaServiceApi
{
    Task<List<VeterinariaDtos>> GetAllAsync();
    Task<VeterinariaDtos?> GetByIdAsync(int id);
    Task<VeterinariaDtos?> CreateAsync(VeterinariaDtos veterinariaDtos);
    Task<bool> UpdateAsync(int id, VeterinariaDtos veterinariaDtos);
    Task<bool> DeleteAsync(int id);
    Task<VeterinariaDtos?> GetByUserAsync(int userId);
}