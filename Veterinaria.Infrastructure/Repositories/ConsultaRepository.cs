using Microsoft.EntityFrameworkCore;
using Veterinaria.Domain.Entities;
using Veterinaria.Domain.Interface;
using Veterinaria.Infrastructure.Data;

public class ConsultaRepository : IConsultaInterface
{
    private readonly ApplicationDbContext _context;

    public ConsultaRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Consulta consulta)
    {
        await _context.Consultas.AddAsync(consulta);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var consulta = await GetByIdAsync(id);
        if (consulta != null)
        {
            _context.Consultas.Remove(consulta);
            await _context.SaveChangesAsync();
        }
    }

    public Task<bool> ExistsAsync(int id)
    {
        return _context.Consultas.AnyAsync(c => c.Id == id);
    }

    public async Task<IEnumerable<Consulta>> GetAllAsync()
    {
        return await _context.Consultas
        .Include(c => c.Mascota)
            .ThenInclude(m => m!.Cliente)
                .ThenInclude(c => c!.User)
        .Include(c => c.Veterinario)
            .ThenInclude(v => v!.User)
        .Include(c => c.TipoConsulta)
        .OrderByDescending(c => c.Fecha)
        .ToListAsync();
    }

    public async Task<Consulta?> GetByIdAsync(int id)
    {
        return await _context.Consultas
        .Include(c => c.Mascota)
        .ThenInclude(m => m!.Cliente)
        .ThenInclude(c => c!.User)
        .Include(c => c.Veterinario)
        .ThenInclude(v => v!.User)
        .Include(c => c.TipoConsulta)
        .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<IEnumerable<Consulta>> GetByMascotaIdAsync(int mascotaId)
    {
        return await _context.Consultas
           .Include(c => c.Mascota)
               .ThenInclude(m => m!.Cliente)
                   .ThenInclude(c => c!.User)
           .Include(c => c.Veterinario)
               .ThenInclude(v => v!.User)
           .Include(c => c.TipoConsulta)
           .Where(c => c.MascotaId == mascotaId)
           .OrderByDescending(c => c.Fecha)
           .ToListAsync();
    }

    public async Task<IEnumerable<Consulta>> GetByTipoConsultaIdAsync(int tipoConsultaId)
    {
        return await _context.Consultas
        .Include(c => c.Mascota)
            .ThenInclude(m => m!.Cliente)
                .ThenInclude(c => c!.User)
        .Include(c => c.Veterinario)
            .ThenInclude(v => v!.User)
        .Include(c => c.TipoConsulta)
        .Where(c => c.TipoConsultaId == tipoConsultaId)
        .OrderByDescending(c => c.Fecha)
        .ToListAsync();
    }

    public async Task<IEnumerable<Consulta>> GetByMascotaIdsAsync(List<int> mascotaIds)
    {
        return await _context.Consultas
            .Include(c => c.Mascota)
                .ThenInclude(m => m!.Cliente)
                    .ThenInclude(c => c!.User)
            .Include(c => c.Veterinario)
                .ThenInclude(v => v!.User)
            .Include(c => c.TipoConsulta)
            .Where(c => mascotaIds.Contains(c.MascotaId))
            .OrderByDescending(c => c.Fecha)
            .ToListAsync();
    }

    public async Task<IEnumerable<Consulta>> GetByVeterinarioIdAsync(int veterinarioId)
    {
        return await _context.Consultas
       .Include(c => c.Mascota)
           .ThenInclude(m => m!.Cliente)
               .ThenInclude(c => c!.User)
       .Include(c => c.Veterinario)
           .ThenInclude(v => v!.User)
       .Include(c => c.TipoConsulta)
       .Where(c => c.VeterinarioId == veterinarioId)
       .OrderByDescending(c => c.Fecha)
       .ToListAsync();
    }

    public async Task UpdateAsync(Consulta consulta)
    {
        _context.Consultas.Update(consulta);
        await _context.SaveChangesAsync();
    }
}
