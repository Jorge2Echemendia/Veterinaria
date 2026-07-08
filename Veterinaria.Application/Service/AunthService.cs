using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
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

    private const string VeterinarioKeyword = "Vet123";
    private const string AdminKeyword = "Admin123";

    public AuthService(
        IUsersInterface userRepository,
        IClienteRepository clienteRepository,
        IVeterinarioInterface veterinarioRepository,
        IPasswordHasher passwordHasher,
        IConfiguration configuration,
        IMapper mapper)
    {
        _usersInterface = userRepository;
        _clienteRepository = clienteRepository;
        _veterinarioRepository = veterinarioRepository;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
        _mapper = mapper;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto)
    {
        var existingUser = await _usersInterface.GetByEmailAsync(registerDto.Email);
        if (existingUser != null)
            throw new ArgumentException("El email ya está registrado");

        var rol = DetermineRoleFromPassword(registerDto.Password);

        var user = new User
        {
            Nombre = registerDto.Nombre,
            Apellido = registerDto.Apellido,
            Email = registerDto.Email.ToLower(),
            Password = _passwordHasher.HashPassword(registerDto.Password),
            Telefono = registerDto.Telefono,
            Direccion = registerDto.Direccion,
            FechaRegistro = DateTime.UtcNow,
            Rol = rol.ToString()
        };

        await _usersInterface.AddAsync(user);

        if (rol == UserRole.Cliente)
        {
            var cliente = new Cliente { UserId = user.Id };
            await _clienteRepository.AddAsync(cliente);
        }
        else if (rol == UserRole.Veterinario)
        {
            var veterinario = new Veterinario { UserId = user.Id, Activo = true };
            await _veterinarioRepository.AddAsync(veterinario);
        }

        var token = GenerateJwtToken(user);

        return new AuthResponseDto
        {
            Token = token,
            TokenExpiration = DateTime.UtcNow.AddHours(24),
            User = _mapper.Map<UserDto>(user)
        };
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
            TokenExpiration = DateTime.UtcNow.AddHours(24),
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

    private UserRole DetermineRoleFromPassword(string password)
    {
        if (password.Contains(AdminKeyword))
            return UserRole.Administrador;
        if (password.Contains(VeterinarioKeyword))
            return UserRole.Veterinario;

        return UserRole.Cliente;
    }

    private string GenerateJwtToken(User user)
    {
        var claimsList = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, $"{user.Nombre} {user.Apellido}"),
            new Claim(ClaimTypes.Role, user.Rol.ToString()),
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
            expires: DateTime.UtcNow.AddHours(24),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public async Task<bool> ResetPasswordAsync(string email, string newPassword)
    {
        var user = await _usersInterface.GetByEmailAsync(email);
        if (user == null) return false;

        user.Password = _passwordHasher.HashPassword(newPassword);
        await _usersInterface.UpdateUserAsync(user);

        return true;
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
            Console.WriteLine("Aqui Aplication ok");
            return user != null ? _mapper.Map<UserDto>(user) : null;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Aqui Aplication error");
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