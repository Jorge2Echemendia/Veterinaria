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
        try
        {
            return await _context.Mascotas
            .Include(m => m.Especie)
            .Include(m => m.Cliente)
                .ThenInclude(c => c.User)
            .ToListAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error:{ex.Message}");
            throw;
        }

    }

    public async Task<Mascota> GetByIdAsync(int id)
    {
        try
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
        catch (Exception ex)
        {
            Console.WriteLine($"Error:{ex.Message}");
            throw;
        }

    }

    public async Task AddAsync(Mascota mascota)
    {
        try
        {
            await _context.Mascotas.AddAsync(mascota);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error:{ex.Message}");
            throw;
        }

    }

    public async Task UpdateAsync(Mascota mascota)
    {
        try
        {
            _context.Mascotas.Update(mascota);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al actualizar mascota:{ex.Message}");
            throw;
        }
    }

    public async Task DeleteAsync(int id)
    {
        try
        {
            var mascota = await _context.Mascotas.FindAsync(id);
            if (mascota != null)
            {
                _context.Mascotas.Remove(mascota);
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new ArgumentNullException("El id para eliminar mascota es nulo");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al eliminar mascota:{ex.Message}");
            throw;
        }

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