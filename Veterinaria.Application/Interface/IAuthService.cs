using Veterinaria.Application.DTOs.Auth;

namespace Veterinaria.Application.Interface;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto);
    Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
    Task<UserDto> CreateVeterinarioAsync(CrearVeterinarioDto dto);
    Task ChangePasswordAsync(int userId, ChangePasswordDto dto);
    Task<string?> ResetPasswordAsAdminAsync(int userId);
    Task<bool> UserExistsAsync(string email);
    Task<bool> DeleteUserAsync(int id);
    Task<bool> UpdateUserAsync(UserDto userDto);
    Task<UserDto?> GetUserByIdAsync(int id);
    Task<UserDto?> GetUserByEmailAsync(string email);
}
