using System.Security.Claims;
using Veterinaria.Domain.Entities;
using Veterinaria.Domain.Enums;
using Veterinaria.Domain.Interface;
using Veterinaria.Domain.Repositories;

namespace Veterinaria.API.Security;

/// <summary>
/// Resuelve quién llama a la API y decide si puede acceder a un recurso concreto.
/// El rol por sí solo no basta: un cliente no debe poder leer ni modificar los
/// datos de otro cliente cambiando un id en la URL.
/// </summary>
public class CurrentUserAccess
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IClienteRepository _clienteRepository;
    private readonly IVeterinarioInterface _veterinarioRepository;
    private readonly IMascotaInterface _mascotaRepository;

    public CurrentUserAccess(
        IHttpContextAccessor httpContextAccessor,
        IClienteRepository clienteRepository,
        IVeterinarioInterface veterinarioRepository,
        IMascotaInterface mascotaRepository)
    {
        _httpContextAccessor = httpContextAccessor;
        _clienteRepository = clienteRepository;
        _veterinarioRepository = veterinarioRepository;
        _mascotaRepository = mascotaRepository;
    }

    private ClaimsPrincipal Principal =>
        _httpContextAccessor.HttpContext?.User ?? new ClaimsPrincipal(new ClaimsIdentity());

    public int? UserId =>
        int.TryParse(Principal.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    public string Role => Principal.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

    public bool IsAdministrador => Role == UserRole.Administrador.ToString();
    public bool IsVeterinario => Role == UserRole.Veterinario.ToString();
    public bool IsCliente => Role == UserRole.Cliente.ToString();

    /// <summary>Personal de la clínica: administradores y veterinarios.</summary>
    public bool IsStaff => IsAdministrador || IsVeterinario;

    public async Task<Cliente?> GetClienteAsync()
    {
        var userId = UserId;
        return userId == null ? null : await _clienteRepository.GetByUserIdAsync(userId.Value);
    }

    public async Task<Veterinario?> GetVeterinarioAsync()
    {
        var userId = UserId;
        return userId == null ? null : await _veterinarioRepository.GetByUserIdAsync(userId.Value);
    }

    /// <summary>El cliente autenticado es el dueño del perfil, o quien llama es personal.</summary>
    public async Task<bool> CanAccessClienteAsync(int clienteId)
    {
        if (IsStaff) return true;

        var cliente = await GetClienteAsync();
        return cliente != null && cliente.Id == clienteId;
    }

    /// <summary>El cliente autenticado es el dueño de la mascota, o quien llama es personal.</summary>
    public async Task<bool> CanAccessMascotaAsync(int mascotaId)
    {
        if (IsStaff) return true;

        var mascota = await _mascotaRepository.GetByIdAsync(mascotaId);
        if (mascota == null) return false;

        var cliente = await GetClienteAsync();
        return cliente != null && cliente.Id == mascota.ClienteId;
    }

    /// <summary>El veterinario autenticado es el autor del recurso, o quien llama es administrador.</summary>
    public async Task<bool> CanManageVeterinarioAsync(int veterinarioId)
    {
        if (IsAdministrador) return true;

        var veterinario = await GetVeterinarioAsync();
        return veterinario != null && veterinario.Id == veterinarioId;
    }
}
