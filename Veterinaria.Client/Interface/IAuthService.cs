using Microsoft.AspNetCore.Identity.Data;
using Veterinaria.Application.DTOs.Auth;

namespace Veterinaria.Client.Interface;

public interface IAuthServiceApi
{
    Task<AuthResponseDto?> LoginAsync(string email, string password);
    Task<AuthResponseDto?> RegisterAsync(RegisterDto request);
    Task LogoutAsync();
    Task<bool> IsAuthenticatedAsync();

    Task<bool> ResetPasswordAsync(string email, string newPassword);
    Task<bool> CheckEmailAsync(string email);
    Task<UserDto?> GetUserAsync(int id);
    Task<UserDto?> GetCurrentUserAsync();
    Task<bool> UpdateUserAsync(UserDto userDto);
    Task<bool> DeleteUserAsync(int id);
    Task<string?> GetTokenAsync();
    event EventHandler AuthenticationStateChanged;
}