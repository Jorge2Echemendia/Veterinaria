using Microsoft.EntityFrameworkCore;
using Veterinaria.Domain.Entities;
using Veterinaria.Domain.Interface;
using Veterinaria.Infrastructure.Data;

namespace Veterinaria.Infrastructure.Repositories;

public class PesoHistorialRepository : IPesoHistorialInterface
{
    private readonly ApplicationDbContext _context;

    public PesoHistorialRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PesoHistorial?> GetByIdAsync(int id)
    {
        return await _context.PesosHistorial.FindAsync(id);
    }

    public async Task<IEnumerable<PesoHistorial>> GetByMascotaIdAsync(int mascotaId)
    {
        return await _context.PesosHistorial
            .Where(p => p.MascotaId == mascotaId)
            .OrderByDescending(p => p.Fecha)
            .ToListAsync();
    }

    public async Task AddAsync(PesoHistorial peso)
    {
        await _context.PesosHistorial.AddAsync(peso);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var p = await _context.PesosHistorial.FindAsync(id);
        if (p != null)
        {
            _context.PesosHistorial.Remove(p);
            await _context.SaveChangesAsync();
        }
    }
}
