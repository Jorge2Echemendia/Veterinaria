using Veterinaria.Application.DTOs.Auth;

namespace Veterinaria.Client.Interface;

public interface IAuthServiceApi
{
    Task<AuthResponseDto?> LoginAsync(string email, string password);
    Task<AuthResponseDto?> RegisterAsync(RegisterDto request);
    Task LogoutAsync();
    Task<bool> IsAuthenticatedAsync();

    Task<bool> ChangePasswordAsync(string currentPassword, string newPassword);
    Task<string?> ResetPasswordAsAdminAsync(int userId);
    Task<UserDto?> CreateVeterinarioAsync(CrearVeterinarioDto dto);
    Task<UserDto?> GetUserAsync(int id);
    Task<UserDto?> GetCurrentUserAsync();
    Task<bool> UpdateUserAsync(UserDto userDto);
    Task<bool> DeleteUserAsync(int id);
    Task<string?> GetTokenAsync();
    event EventHandler AuthenticationStateChanged;
}
