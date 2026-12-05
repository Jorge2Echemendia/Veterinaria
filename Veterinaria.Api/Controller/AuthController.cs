using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Veterinaria.Application.DTOs;
using Veterinaria.Application.DTOs.Auth;
using Veterinaria.Application.Interface;

namespace Veterinaria.API.Controllers;

[Route("api/auth")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto registerDto)
    {
        try
        {
            _logger.LogInformation("Registro de usuario:{Email}", registerDto.Email);
            var result = await _authService.RegisterAsync(registerDto);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Error en registro :{Email}", registerDto.Email);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error interno en registro :{Email}", registerDto.Email);
            return StatusCode(500, "Error interno del servidor");
        }
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto loginDto)
    {
        try
        {
            _logger.LogInformation("Login de usuario {Email}", loginDto.Email);
            var result = await _authService.LoginAsync(loginDto);
            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Credenciales inválidas:{Email}", loginDto.Email);
            return Unauthorized(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error interno en login:{Email}", loginDto.Email);
            return StatusCode(500, "Error interno en el Servidor");
        }
    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword(ChangePasswordDto changePasswordDto)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        try
        {
            await _authService.ChangePasswordAsync(userId, changePasswordDto);
            return NoContent();
        }
        catch (UnauthorizedAccessException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al cambiar la contraseña del usuario {UserId}", userId);
            return StatusCode(500, "Error interno del servidor");
        }
    }

    [HttpPost("{id:int}/reset-password")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> ResetPassword(int id)
    {
        try
        {
            var temporaryPassword = await _authService.ResetPasswordAsAdminAsync(id);
            if (temporaryPassword == null)
                return NotFound();

            return Ok(new { temporaryPassword });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al restablecer la contraseña del usuario {UserId}", id);
            return StatusCode(500, "Error interno del servidor");
        }
    }

    [HttpPost("crear-veterinario")]
    [Authorize(Roles = "Administrador")]
    public async Task<ActionResult<UserDto>> CreateVeterinario(CrearVeterinarioDto dto)
    {
        try
        {
            var user = await _authService.CreateVeterinarioAsync(dto);
            return Ok(user);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear veterinario {Email}", dto.Email);
            return StatusCode(500, "Error interno del servidor");
        }
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> UpdateUser(int id, UserDto userDto)
    {
        if (!User.IsInRole("Administrador"))
        {
            var selfIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(selfIdClaim, out var selfId) || selfId != id)
                return Forbid();
        }

        try
        {
            userDto.Id = id;
            var success = await _authService.UpdateUserAsync(userDto);
            return success ? NoContent() : NotFound();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar usuario: {Id}", id);
            return StatusCode(500, "Error interno del servidor");
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        try
        {
            var success = await _authService.DeleteUserAsync(id);
            return success ? NoContent() : NotFound();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar usuario: {id}", id);
            return StatusCode(500, "Error interno del servidor");
        }
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<UserDto>> GetCurrentUser()
    {
        try
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
                return Unauthorized();

            var user = await _authService.GetUserByIdAsync(userId);
            if (user == null) return NotFound();
            return Ok(user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener usuario actual");
            return StatusCode(500, "Error interno del servidor");
        }
    }

    [HttpGet("{id}")]
    [Authorize]
    public async Task<ActionResult<UserDto>> GetUser(int id)
    {
        if (!User.IsInRole("Administrador"))
        {
            var selfIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(selfIdClaim, out var selfId) || selfId != id)
                return Forbid();
        }

        try
        {
            var user = await _authService.GetUserByIdAsync(id);
            if (user == null) return NotFound();
            return Ok(user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener usuario: {id}", id);
            return StatusCode(500, "Error interno del servidor");
        }
    }
}