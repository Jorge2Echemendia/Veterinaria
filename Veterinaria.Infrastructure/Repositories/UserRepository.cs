using Microsoft.EntityFrameworkCore;
using Veterinaria.Domain.Entities;
using Veterinaria.Domain.Interface;
using Veterinaria.Domain.Repositories;
using Veterinaria.Infrastructure.Data;

namespace Veterinaria.Infrastructure.Repositories;

public class UserRepository : IUsersInterface
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(User user)
    {
        try
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al adicionar juego:{ex.Message}");
        }
    }

    public async Task<bool> ExistsAsync(string email)
    {
        try
        {
            return await _context.Users.AnyAsync(u => u.Email.ToLower() == email.ToLower());
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error para saber si existe{ex.Message}");
            throw;
        }
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        try
        {
            return await _context.Users.Include(u => u.Cliente).Include(u => u.Veterinario).FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ErrorEventArgs obtener ussuario con email:{ex.Message}");
            throw;
        }
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        try
        {
            return await _context.Users.Include(u => u.Cliente).Include(u => u.Veterinario).FirstOrDefaultAsync(u => u.Id == id);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($"Error al obtener id:{ex.Message}");
            throw;
        }
    }

    public async Task UpdateUserAsync(User user)
    {
        try
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($"Error al actualizar usuario:{ex.Message}");
            throw;
        }
    }
    public async Task DeleteAsync(int id)
    {
        var user = await GetByIdAsync(id);
        if (user != null)
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }
    }
}