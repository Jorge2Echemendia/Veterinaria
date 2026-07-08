namespace Veterinaria.Application.DTOs.Auth;

public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public DateTime TokenExpiration { get; set; }
    public UserDto User { get; set; } = null!;
}