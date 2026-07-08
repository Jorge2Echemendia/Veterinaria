

using Veterinaria.Domain.Entities;

namespace Veterinaria.Domain.Interface;

public interface IUsersInterface
{
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByEmailAsync(string email);
    Task AddAsync(User user);
    Task UpdateUserAsync(User user);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(string email);
}