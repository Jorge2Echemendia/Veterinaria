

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
        try
        {
            await _context.Consultas.AddAsync(consulta);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al crear consulta:{ex.Message}");
        }
    }

    public async Task DeleteAsync(int id)
    {
        try
        {
            var consulta = await GetByIdAsync(id);
            if (consulta != null)
            {
                _context.Consultas.Remove(consulta);
                await _context.SaveChangesAsync();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al eliminar consulta:{ex.Message}");
        }

    }

    public async Task<bool> ExistsAsync(int id)
    {
        try
        {
            return await _context.Consultas.AnyAsync(c => c.Id == id);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al eliminar consulta:{ex.Message}");
            return false;
        }
    }

    public async Task<IEnumerable<Consulta>> GetAllAsync()
    {
        try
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
        catch (Exception ex)
        {
            Console.WriteLine($"Error al obtener todas las consulta:{ex.Message}");
            return null;
        }
    }

    public async Task<Consulta?> GetByIdAsync(int id)
    {
        try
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
        catch (Exception ex)
        {
            Console.WriteLine($"Error al obtener consulta:{ex.Message}");
            return null;
        }
    }

    public async Task<IEnumerable<Consulta>> GetByMascotaIdAsync(int mascotaId)
    {
        try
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
        catch (Exception ex)
        {
            Console.WriteLine($"Error al obtener consultas de  la mascota:{ex.Message}");
            return null;
        }
    }

    public async Task<IEnumerable<Consulta>> GetByTipoConsultaIdAsync(int tipoConsultaId)
    {
        try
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
        catch (Exception ex)
        {
            Console.WriteLine($"Error al obtener consultas por su tipo:{ex.Message}");
            return null;
        }
        ;
    }

    public async Task<IEnumerable<Consulta>> GetByMascotaIdsAsync(List<int> mascotaIds)
    {
        try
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
        catch (Exception ex)
        {
            Console.WriteLine($"Error al obtener consultas por mascotas:{ex.Message}");
            return null;
        }
    }

    public async Task<IEnumerable<Consulta>> GetByVeterinarioIdAsync(int veterinarioId)
    {
        try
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
        catch (Exception ex)
        {
            Console.WriteLine($"Error al obtener consultas por su Veterinario:{ex.Message}");
            return null;
        }
    }

    public async Task UpdateAsync(Consulta consulta)
    {
        try
        {
            _context.Consultas.Update(consulta);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al actualizar Consultas:{ex.Message}");
        }
    }
}