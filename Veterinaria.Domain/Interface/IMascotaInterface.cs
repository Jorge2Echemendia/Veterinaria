// Veterinaria.Domain/Repositories/IMascotaRepository.cs
using Veterinaria.Domain.Entities;
namespace Veterinaria.Domain.Repositories
{
    public interface IMascotaInterface
    {
        Task<IEnumerable<Mascota>> GetAllAsync();
        Task<Mascota> GetByIdAsync(int id);
        Task AddAsync(Mascota mascota);
        Task UpdateAsync(Mascota mascota);
        Task DeleteAsync(int id);
        Task<IEnumerable<Mascota>> GetByClient(int id); 
    }
}