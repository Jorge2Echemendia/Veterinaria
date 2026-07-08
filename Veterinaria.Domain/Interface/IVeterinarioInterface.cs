using Veterinaria.Domain.Entities;

namespace Veterinaria.Domain.Repositories;

public interface IVeterinarioInterface
{
    Task<Veterinario?> GetByIdAsync(int id);
    Task<Veterinario?> GetByUserIdAsync(int userId);
    Task<IEnumerable<Veterinario>> GetAllAsync();
    Task AddAsync(Veterinario veterinario);
    Task UpdateAsync(Veterinario veterinario);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}