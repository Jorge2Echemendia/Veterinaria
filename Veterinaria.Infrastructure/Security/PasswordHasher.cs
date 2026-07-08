

using Veterinaria.Domain.Interface;
namespace Veterinaria.Infrastructure.Security;

public class PasswordHasher : IPasswordHasher
{
    public string HashPassword(string password)
    {
        try
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($"Error al crachear email:{ex.Message}");
            throw;
        }
    }

    public bool VerifyPassword(string password, string hash)
    {
        try
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($"Error a vereficar password:{ex.Message}");
            throw;
        }
    }
}