using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Veterinaria.Application.DTOs.Auth;
using Veterinaria.Application.Interface;
using Veterinaria.Domain.Entities;
using Veterinaria.Domain.Enums;
using Veterinaria.Domain.Interface;
using Veterinaria.Domain.Repositories;
using Veterinaria.Infrastructure.Security;

namespace Veterinaria.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUsersInterface _usersInterface;
    private readonly IClienteRepository _clienteRepository;
    private readonly IVeterinarioInterface _veterinarioRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IConfiguration _configuration;
    private readonly IMapper _mapper;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUsersInterface userRepository,
        IClienteRepository clienteRepository,
        IVeterinarioInterface veterinarioRepository,
        IPasswordHasher passwordHasher,
        IConfiguration configuration,
        IMapper mapper,
        ILogger<AuthService> logger)
    {
        _usersInterface = userRepository;
        _clienteRepository = clienteRepository;
        _veterinarioRepository = veterinarioRepository;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto)
    {
        var email = registerDto.Email.Trim().ToLowerInvariant();

        var existingUser = await _usersInterface.GetByEmailAsync(email);
        if (existingUser != null)
            throw new ArgumentException("El email ya está registrado");

        // El autorregistro crea siempre clientes. Los veterinarios y administradores
        // solo pueden ser creados por un administrador.
        var user = new User
        {
            Nombre = registerDto.Nombre,
            Apellido = registerDto.Apellido,
            Email = email,
            Password = _passwordHasher.HashPassword(registerDto.Password),
            Telefono = registerDto.Telefono,
            Direccion = registerDto.Direccion,
            FechaRegistro = DateTime.UtcNow,
            Rol = UserRole.Cliente.ToString()
        };

        await _usersInterface.AddAsync(user);

        var cliente = new Cliente { UserId = user.Id };
        await _clienteRepository.AddAsync(cliente);

        // Recargamos para que el token incluya el ClienteId recién creado.
        var userWithRelations = await _usersInterface.GetByEmailAsync(email) ?? user;
        var token = GenerateJwtToken(userWithRelations);

        return new AuthResponseDto
        {
            Token = token,
            TokenExpiration = DateTime.UtcNow.AddHours(GetTokenExpireHours()),
            User = _mapper.Map<UserDto>(userWithRelations)
        };
    }

    public async Task<UserDto> CreateVeterinarioAsync(CrearVeterinarioDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        if (await _usersInterface.GetByEmailAsync(email) != null)
            throw new ArgumentException("El email ya está registrado");

        var user = new User
        {
            Nombre = dto.Nombre.Trim(),
            Apellido = dto.Apellido.Trim(),
            Email = email,
            Password = _passwordHasher.HashPassword(dto.Password),
            Telefono = dto.Telefono?.Trim() ?? string.Empty,
            FechaRegistro = DateTime.UtcNow,
            Rol = UserRole.Veterinario.ToString()
        };

        await _usersInterface.AddAsync(user);

        try
        {
            var veterinario = new Veterinario
            {
                UserId = user.Id,
                Especialidad = dto.Especialidad.Trim(),
                Activo = true
            };
            await _veterinarioRepository.AddAsync(veterinario);
        }
        catch
        {
            // Si no se pudo crear el perfil profesional, no dejamos un usuario huérfano.
            await _usersInterface.DeleteAsync(user.Id);
            throw;
        }

        _logger.LogInformation("Veterinario creado por administrador: {Email}", email);
        return _mapper.Map<UserDto>(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
    {
        // 1. Buscar usuario por email
        var user = await _usersInterface.GetByEmailAsync(loginDto.Email.ToLower());
        if (user == null)
            throw new UnauthorizedAccessException("Credenciales inválidas");

        // 2. Verificar contraseña
        if (!_passwordHasher.VerifyPassword(loginDto.Password, user.Password))
            throw new UnauthorizedAccessException("Credenciales inválidas");

        // 3. Generar token
        var token = GenerateJwtToken(user);

        return new AuthResponseDto
        {
            Token = token,
            TokenExpiration = DateTime.UtcNow.AddHours(GetTokenExpireHours()),
            User = _mapper.Map<UserDto>(user)
        };
    }

    public async Task<bool> UpdateUserAsync(UserDto userDto)
    {
        try
        {
            var user = await _usersInterface.GetByIdAsync(userDto.Id);
            if (user == null)
                throw new ArgumentException("Usuario no encontrado");

            user.Nombre = userDto.Nombre;
            user.Apellido = userDto.Apellido;
            user.Telefono = userDto.Telefono;
            await _usersInterface.UpdateUserAsync(user);
            return true;
        }
        catch (Exception ex)
        {

            throw new ApplicationException("Error al actualizar el usuario", ex);
        }
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        try
        {
            // Verificar si el usuario existe
            var user = await _usersInterface.GetByIdAsync(id);
            if (user == null)
                throw new ArgumentException("Usuario no encontrado");

            await _usersInterface.DeleteAsync(id);
            return true;
        }
        catch (Exception ex)
        {
            // Loggear el error si es necesario
            throw new ApplicationException("Error al eliminar el usuario", ex);
        }
    }

    private string GenerateJwtToken(User user)
    {
        var claimsList = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, $"{user.Nombre} {user.Apellido}"),
            new Claim(ClaimTypes.Role, user.Rol),
            new Claim("userId", user.Id.ToString())
        };

        if (user.Cliente != null)
            claimsList.Add(new Claim("ClienteId", user.Cliente.Id.ToString()));

        if (user.Veterinario != null)
            claimsList.Add(new Claim("VeterinarioId", user.Veterinario.Id.ToString()));

        var claims = claimsList.ToArray();

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:Key"] ??
                throw new InvalidOperationException("JWT Key no configurada")));

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(GetTokenExpireHours()),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private int GetTokenExpireHours()
    {
        var value = _configuration["Jwt:ExpireHours"];
        var hours = int.TryParse(value, out var parsed) ? parsed : 2;
        return Math.Clamp(hours, 1, 24);
    }

    public async Task ChangePasswordAsync(int userId, ChangePasswordDto dto)
    {
        var user = await _usersInterface.GetByIdAsync(userId)
            ?? throw new KeyNotFoundException("Usuario no encontrado");

        if (!_passwordHasher.VerifyPassword(dto.CurrentPassword, user.Password))
            throw new UnauthorizedAccessException("La contraseña actual no es correcta");

        if (_passwordHasher.VerifyPassword(dto.NewPassword, user.Password))
            throw new ArgumentException("La nueva contraseña debe ser distinta de la actual");

        user.Password = _passwordHasher.HashPassword(dto.NewPassword);
        await _usersInterface.UpdateUserAsync(user);

        _logger.LogInformation("Contraseña actualizada para el usuario {UserId}", userId);
    }

    public async Task<string?> ResetPasswordAsAdminAsync(int userId)
    {
        var user = await _usersInterface.GetByIdAsync(userId);
        if (user == null)
            return null;

        var temporaryPassword = GenerateTemporaryPassword();
        user.Password = _passwordHasher.HashPassword(temporaryPassword);
        await _usersInterface.UpdateUserAsync(user);

        _logger.LogWarning("Contraseña restablecida por un administrador para el usuario {UserId}", userId);
        return temporaryPassword;
    }

    private static string GenerateTemporaryPassword()
    {
        // Sin caracteres ambiguos (0/O, 1/l/I) para que se pueda dictar o copiar sin errores.
        const string alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789";
        var bytes = RandomNumberGenerator.GetBytes(14);
        return string.Concat(bytes.Select(b => alphabet[b % alphabet.Length]));
    }

    public async Task<bool> UserExistsAsync(string email)
    {
        return await _usersInterface.ExistsAsync(email);
    }

    public async Task<UserDto?> GetUserByIdAsync(int id)
    {
        try
        {
            var user = await _usersInterface.GetByIdAsync(id);
            return user != null ? _mapper.Map<UserDto>(user) : null;
        }
        catch (Exception ex)
        {
            throw new ApplicationException("Error al obtener usuario", ex);
        }
    }

    public async Task<UserDto?> GetUserByEmailAsync(string email)
    {
        try
        {
            var user = await _usersInterface.GetByEmailAsync(email);
            return user != null ? _mapper.Map<UserDto>(user) : null;
        }
        catch (Exception ex)
        {
            throw new ApplicationException("Error al obtener email", ex);
        }
    }

}