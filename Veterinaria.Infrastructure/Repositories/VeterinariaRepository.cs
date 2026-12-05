using Microsoft.EntityFrameworkCore;
using Veterinaria.Domain.Entities;
using Veterinaria.Domain.Interface;
using Veterinaria.Domain.Repositories;
using Veterinaria.Infrastructure.Data;

public class VeterinariaRepository : IVeterinarioInterface
{
    private readonly ApplicationDbContext _context;

    public VeterinariaRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Veterinario veterinario)
    {
        await _context.AddAsync(veterinario);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var veterinario = await GetByIdAsync(id);
        if (veterinario != null)
        {
            _context.Veterinarios.Remove(veterinario);
            await _context.SaveChangesAsync();
        }
    }

    public Task<bool> ExistsAsync(int id)
    {
        return _context.Veterinarios.AnyAsync(v => v.Id == id);
    }

    public async Task<IEnumerable<Veterinario>> GetAllAsync()
    {
        return await _context.Veterinarios.Include(c => c.User).ToListAsync();
    }

    public async Task<Veterinario?> GetByIdAsync(int id)
    {
        var veterinario = await _context.Veterinarios
            .Include(c => c.User).FirstOrDefaultAsync(m => m.Id == id);
        if (veterinario is null)
            throw new ArgumentNullException("Veterinario no encontrado");
        return veterinario;
    }

    public async Task<Veterinario?> GetByUserIdAsync(int userId)
    {
        var veterinario = await _context.Veterinarios
            .Include(c => c.User).FirstOrDefaultAsync(m => m.UserId == userId);
        if (veterinario is null)
            throw new ArgumentNullException("Veterinario no encontrado");
        return veterinario;
    }

    public async Task UpdateAsync(Veterinario veterinario)
    {
        _context.Veterinarios.Update(veterinario);
        await _context.SaveChangesAsync();
    }
}
