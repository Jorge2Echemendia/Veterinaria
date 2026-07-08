using Microsoft.EntityFrameworkCore;
using Veterinaria.Domain.Entities;
using Veterinaria.Domain.Interface;
using Veterinaria.Infrastructure.Data;

namespace Veterinaria.Infrastructure.Repositories;

public class VacunaRepository : IVacunaInterface
{
    private readonly ApplicationDbContext _context;

    public VacunaRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Vacuna?> GetByIdAsync(int id)
    {
        return await _context.Vacunas.FindAsync(id);
    }

    public async Task<IEnumerable<Vacuna>> GetByMascotaIdAsync(int mascotaId)
    {
        return await _context.Vacunas
            .Where(v => v.MascotaId == mascotaId)
            .OrderByDescending(v => v.FechaAplicacion)
            .ToListAsync();
    }

    public async Task AddAsync(Vacuna vacuna)
    {
        await _context.Vacunas.AddAsync(vacuna);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var vac = await _context.Vacunas.FindAsync(id);
        if (vac != null)
        {
            _context.Vacunas.Remove(vac);
            await _context.SaveChangesAsync();
        }
    }
}
