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
        try
        {
            await _context.AddAsync(veterinario);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al crear veterinario:{ex.Message}");
        }
    }

    public async Task DeleteAsync(int id)
    {
        try
        {
            var veterinaria = await GetByIdAsync(id);
            if (veterinaria != null)
            {
                _context.Veterinarios.Remove(veterinaria);
                await _context.SaveChangesAsync();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al eliminar veterinario:{ex.Message}");
        }
    }

    public async Task<bool> ExistsAsync(int id)
    {
        try
        {
            return await _context.Veterinarios.AnyAsync(c => c.Id == id);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al eliminar consulta:{ex.Message}");
            return false;
        }
    }

    public async Task<IEnumerable<Veterinario>> GetAllAsync()
    {
        try
        {
            return await _context.Veterinarios.Include(c => c.User)
            .ToListAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error para obtener a todos los veterinarios:{ex.Message}");
            throw;
        }
    }

    public async Task<Veterinario?> GetByIdAsync(int id)
    {
        try
        {
            var veterinario = await _context.Veterinarios
            .Include(c => c.User).FirstOrDefaultAsync(m => m.Id == id);
            if (veterinario is null)
                throw new ArgumentNullException("Veterinario no encontrado");
            return veterinario;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Hubo un problema al encontrar el veterinario por su id:{ex.Message}");
            throw;
        }
    }

    public async Task<Veterinario?> GetByUserIdAsync(int userId)
    {
        try
        {
            var veterinario = await _context.Veterinarios
            .Include(c => c.User).FirstOrDefaultAsync(m => m.UserId == userId);
            if (veterinario is null)
                throw new ArgumentNullException("Veterinario no encontrado");
            return veterinario;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Hubo un problema al encontrar el veterinario por el id del usuario:{ex.Message}");
            throw;
        }
    }

    public async Task UpdateAsync(Veterinario veterinario)
    {
        try
        {
            _context.Veterinarios.Update(veterinario);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al actualizar los datos del veterinario:${ex.Message}");
            throw;
        }
    }
}