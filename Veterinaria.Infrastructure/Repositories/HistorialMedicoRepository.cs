using Microsoft.EntityFrameworkCore;
using Veterinaria.Domain.Entities;
using Veterinaria.Domain.Interface;
using Veterinaria.Infrastructure.Data;

namespace Veterinaria.Infrastructure.Repositories;

public class HistorialMedicoRepository : IHistorialMedicoInterface
{
    private readonly ApplicationDbContext _context;

    public HistorialMedicoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<HistorialMedico?> GetByIdAsync(int id)
    {
        return await _context.HistorialesMedicos.FindAsync(id);
    }

    public async Task<IEnumerable<HistorialMedico>> GetByMascotaIdAsync(int mascotaId)
    {
        return await _context.HistorialesMedicos
            .Where(h => h.MascotaId == mascotaId)
            .OrderByDescending(h => h.Fecha)
            .ToListAsync();
    }

    public async Task AddAsync(HistorialMedico historial)
    {
        await _context.HistorialesMedicos.AddAsync(historial);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var historial = await _context.HistorialesMedicos.FindAsync(id);
        if (historial != null)
        {
            _context.HistorialesMedicos.Remove(historial);
            await _context.SaveChangesAsync();
        }
    }
}
