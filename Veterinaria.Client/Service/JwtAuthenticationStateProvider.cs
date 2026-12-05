using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Authorization;
using Veterinaria.Client.Interface;

namespace Veterinaria.Client.Service;

/// <summary>
/// Traduce el JWT guardado en localStorage a un <see cref="ClaimsPrincipal"/> para que
/// AuthorizeRouteView pueda proteger las páginas del cliente.
/// La firma del token la valida la API en cada petición; aquí solo se leen sus claims
/// para decidir qué mostrar en la interfaz.
/// </summary>
public class JwtAuthenticationStateProvider : AuthenticationStateProvider
{
    private static readonly AuthenticationState AnonymousState =
        new(new ClaimsPrincipal(new ClaimsIdentity()));

    private readonly IAuthServiceApi _authService;
    private readonly ILogger<JwtAuthenticationStateProvider> _logger;

    public JwtAuthenticationStateProvider(
        IAuthServiceApi authService,
        ILogger<JwtAuthenticationStateProvider> logger)
    {
        _authService = authService;
        _logger = logger;
        _authService.AuthenticationStateChanged += (_, _) => Refresh();
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        try
        {
            var token = await _authService.GetTokenAsync();
            if (string.IsNullOrWhiteSpace(token))
                return AnonymousState;

            var claims = LeerClaims(token);
            if (claims.Count == 0)
                return AnonymousState;

            var identity = new ClaimsIdentity(claims, "jwt");
            return new AuthenticationState(new ClaimsPrincipal(identity));
        }
        catch (Exception ex)
        {
            // Durante el arranque puede no haber JS disponible; se trata como anónimo.
            _logger.LogDebug(ex, "No se pudo leer la sesión guardada.");
            return AnonymousState;
        }
    }

    private void Refresh()
    {
        try
        {
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "No se pudo actualizar el estado de autenticación.");
        }
    }

    private static List<Claim> LeerClaims(string token)
    {
        var partes = token.Split('.');
        if (partes.Length != 3)
            return new List<Claim>();

        var payload = partes[1].Replace('-', '+').Replace('_', '/');
        payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');

        using var documento = JsonDocument.Parse(Convert.FromBase64String(payload));
        var raiz = documento.RootElement;

        if (raiz.TryGetProperty("exp", out var exp) &&
            exp.TryGetInt64(out var segundos) &&
            DateTimeOffset.FromUnixTimeSeconds(segundos) <= DateTimeOffset.UtcNow)
            return new List<Claim>();

        var claims = new List<Claim>();
        Agregar(claims, raiz, ClaimTypes.NameIdentifier, "nameid", ClaimTypes.NameIdentifier);
        Agregar(claims, raiz, ClaimTypes.Name, "unique_name", ClaimTypes.Name);
        Agregar(claims, raiz, ClaimTypes.Email, "email", ClaimTypes.Email);
        Agregar(claims, raiz, ClaimTypes.Role, "role", ClaimTypes.Role);
        Agregar(claims, raiz, "userId", "userId");
        return claims;
    }

    private static void Agregar(List<Claim> claims, JsonElement raiz, string tipoClaim, params string[] clavesJwt)
    {
        foreach (var clave in clavesJwt)
        {
            if (!raiz.TryGetProperty(clave, out var valor))
                continue;

            var texto = valor.ValueKind == JsonValueKind.String ? valor.GetString() : valor.ToString();
            if (!string.IsNullOrWhiteSpace(texto))
                claims.Add(new Claim(tipoClaim, texto));

            return;
        }
    }
}
