// Veterinaria.Infrastructure/Repositories/MascotaRepository.cs
using Microsoft.EntityFrameworkCore;
using Veterinaria.Domain.Entities;
using Veterinaria.Domain.Repositories;
using Veterinaria.Infrastructure.Data;

namespace Veterinaria.Infrastructure.Repositories;

public class MascotaRepository : IMascotaInterface
{
    private readonly ApplicationDbContext _context;

    public MascotaRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Mascota>> GetAllAsync()
    {
        return await _context.Mascotas
            .Include(m => m.Especie)
            .Include(m => m.Cliente)
                .ThenInclude(c => c.User)
            .ToListAsync();
    }

    public async Task<Mascota> GetByIdAsync(int id)
    {
        var mascota = await _context.Mascotas
            .Include(m => m.Especie)
            .Include(m => m.Cliente)
                .ThenInclude(c => c!.User)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (mascota is null)
            throw new ArgumentNullException("Mascota no encontrado");

        return mascota;
    }

    public async Task AddAsync(Mascota mascota)
    {
        await _context.Mascotas.AddAsync(mascota);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Mascota mascota)
    {
        _context.Mascotas.Update(mascota);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var mascota = await _context.Mascotas.FindAsync(id);

        if (mascota is null)
            throw new ArgumentNullException("El id para eliminar mascota es nulo");

        _context.Mascotas.Remove(mascota);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Mascota>> GetByClient(int id)
    {
        return await _context.Mascotas
            .Include(m => m.Especie)
            .Include(m => m.Cliente)
                .ThenInclude(c => c!.User)
            .Where(m => m.ClienteId == id)
            .ToListAsync();
    }
}
