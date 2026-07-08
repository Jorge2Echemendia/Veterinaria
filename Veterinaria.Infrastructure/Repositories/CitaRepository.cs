using Microsoft.EntityFrameworkCore;
using Veterinaria.Domain.Entities;
using Veterinaria.Domain.Interface;
using Veterinaria.Infrastructure.Data;

namespace Veterinaria.Infrastructure.Repositories;

public class CitaRepository : ICitaInterface
{
    private readonly ApplicationDbContext _context;

    public CitaRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Cita?> GetByIdAsync(int id)
    {
        return await _context.Citas
            .Include(c => c.Mascota)
            .Include(c => c.Veterinario).ThenInclude(v => v!.User)
            .Include(c => c.Cliente).ThenInclude(cl => cl!.User)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<IEnumerable<Cita>> GetByClienteIdAsync(int clienteId)
    {
        return await _context.Citas
            .Include(c => c.Mascota)
            .Include(c => c.Veterinario).ThenInclude(v => v!.User)
            .Where(c => c.ClienteId == clienteId)
            .OrderByDescending(c => c.FechaSolicitada)
            .ToListAsync();
    }

    public async Task<IEnumerable<Cita>> GetByVeterinarioIdAsync(int veterinarioId)
    {
        return await _context.Citas
            .Include(c => c.Mascota)
            .Include(c => c.Cliente).ThenInclude(cl => cl!.User)
            .Where(c => c.VeterinarioId == veterinarioId)
            .OrderByDescending(c => c.FechaSolicitada)
            .ToListAsync();
    }

    public async Task<IEnumerable<Cita>> GetPendientesByVeterinarioIdAsync(int veterinarioId)
    {
        return await _context.Citas
            .Include(c => c.Mascota)
            .Include(c => c.Cliente).ThenInclude(cl => cl!.User)
            .Where(c => c.VeterinarioId == veterinarioId && c.Estado == "Pendiente")
            .OrderBy(c => c.FechaSolicitada)
            .ToListAsync();
    }

    public async Task<IEnumerable<Cita>> GetConflictosAsync(int veterinarioId, DateTime fecha, TimeSpan inicio, TimeSpan fin)
    {
        return await _context.Citas
            .Where(c => c.VeterinarioId == veterinarioId
                && c.FechaSolicitada.Date == fecha.Date
                && c.Estado != "Rechazada"
                && c.Estado != "Cancelada"
                && c.HoraInicio < fin
                && c.HoraFin > inicio)
            .ToListAsync();
    }

    public async Task AddAsync(Cita cita)
    {
        await _context.Citas.AddAsync(cita);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Cita cita)
    {
        _context.Citas.Update(cita);
        await _context.SaveChangesAsync();
    }
}
