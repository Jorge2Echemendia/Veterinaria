using Microsoft.EntityFrameworkCore;
using Veterinaria.Domain.Entities;
using Veterinaria.Domain.Interface;
using Veterinaria.Infrastructure.Data;

namespace Veterinaria.Infrastructure.Repositories;

public class MensajeRepository : IMensajeInterface
{
    private readonly ApplicationDbContext _context;

    public MensajeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Mensaje?> GetByIdAsync(int id)
    {
        return await _context.Mensajes
            .Include(m => m.Remitente)
            .Include(m => m.Destinatario)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<IEnumerable<Mensaje>> GetByRemitenteAsync(int userId)
    {
        return await _context.Mensajes
            .Include(m => m.Remitente)
            .Include(m => m.Destinatario)
            .Where(m => m.RemitenteId == userId)
            .OrderByDescending(m => m.FechaEnvio)
            .ToListAsync();
    }

    public async Task<IEnumerable<Mensaje>> GetByDestinatarioAsync(int userId)
    {
        return await _context.Mensajes
            .Include(m => m.Remitente)
            .Include(m => m.Destinatario)
            .Where(m => m.DestinatarioId == userId)
            .OrderByDescending(m => m.FechaEnvio)
            .ToListAsync();
    }

    public async Task<IEnumerable<Mensaje>> GetConversacionesVeterinarioAsync(int veterinarioUserId)
    {
        return await _context.Mensajes
            .Include(m => m.Remitente)
            .Include(m => m.Destinatario)
            .Where(m => m.DestinatarioId == veterinarioUserId || m.RemitenteId == veterinarioUserId)
            .OrderByDescending(m => m.FechaEnvio)
            .ToListAsync();
    }

    public async Task AddAsync(Mensaje mensaje)
    {
        await _context.Mensajes.AddAsync(mensaje);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Mensaje mensaje)
    {
        _context.Mensajes.Update(mensaje);
        await _context.SaveChangesAsync();
    }
}
