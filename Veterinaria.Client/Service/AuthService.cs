using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.JSInterop;
using Veterinaria.Application.DTOs;
using Veterinaria.Application.DTOs.Auth;
using Veterinaria.Client.Interface;
using Microsoft.Extensions.Logging;

namespace Veterinaria.Client.Service;

public class AuthService : IAuthServiceApi
{
    private readonly HttpClient _httpClient;
    private readonly IJSRuntime _jsRuntime;
    private readonly ILogger<AuthService> _logger;
    public event EventHandler AuthenticationStateChanged;

    public AuthService(HttpClient httpClient, IJSRuntime jsRuntime, ILogger<AuthService> logger)
    {
        _httpClient = httpClient;
        _jsRuntime = jsRuntime;
        _logger = logger;
    }

    public async Task<AuthResponseDto?> LoginAsync(string email, string password)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/login",
                new { Email = email, Password = password });

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
                if (result != null)
                {
                    await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "authToken", result.Token);
                    _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.Token);
                    AuthenticationStateChanged?.Invoke(this, EventArgs.Empty);
                    return result;
                }
            }
            return null;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Error al intentar loguear al usuario para {Email}", email);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error desconocido en LoginAsync.");
            return null;
        }
    }

    public async Task<bool> ResetPasswordAsync(string email, string newPassword)
    {
        try
        {
            var resetDto = new ResetPasswordDto { Email = email, NewPassword = newPassword };
            var response = await _httpClient.PostAsJsonAsync("api/auth/reset-password", resetDto);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error en ResetPasswordAsync.");
            return false;
        }
    }

    public async Task<AuthResponseDto?> RegisterAsync(RegisterDto request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/register", request);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
                if (result != null)
                {
                    await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "authToken", result.Token);
                    _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.Token);
                    AuthenticationStateChanged?.Invoke(this, EventArgs.Empty);
                    return result;
                }
            }
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error en RegisterAsync.");
            return null;
        }
    }

    public async Task LogoutAsync()
    {
        await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", "authToken");
        _httpClient.DefaultRequestHeaders.Authorization = null;
        AuthenticationStateChanged?.Invoke(this, EventArgs.Empty);
    }

    public async Task<bool> IsAuthenticatedAsync()
    {
        if (_httpClient.DefaultRequestHeaders.Authorization != null)
            return true;

        try
        {
            var token = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", "authToken");
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                return true;
            }
            return false;
        }
        catch
        {
            return false;
        }
    }

    public async Task<UserDto?> GetUserAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/auth/{id}");
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<UserDto>();
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error en GetUserAsync.");
            return null;
        }
    }

    public async Task<UserDto?> GetCurrentUserAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/auth/me");
            Console.WriteLine("Aqui Clinet");
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<UserDto>();
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error en GetCurrentUserAsync.");
            return null;
        }
    }

    public async Task<bool> CheckEmailAsync(string email)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/auth/check-email/{email}");
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<bool>();
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error en CheckEmailAsync.");
            return false;
        }
    }

    public async Task<bool> UpdateUserAsync(UserDto userDto)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"api/auth/{userDto.Id}", userDto);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error en UpdateUserAsync.");
            return false;
        }
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"api/auth/{id}");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error en DeleteUserAsync.");
            return false;
        }
    }

    public async Task<string?> GetTokenAsync()
    {
        try
        {
            return await _jsRuntime.InvokeAsync<string>("localStorage.getItem", "authToken");
        }
        catch
        {
            return null;
        }
    }
}