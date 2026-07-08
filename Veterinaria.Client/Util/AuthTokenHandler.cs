using System.Net.Http.Headers;
using Microsoft.JSInterop;

namespace Veterinaria.Client.Util;

public class AuthTokenHandler : DelegatingHandler
{
    private readonly IJSRuntime _jsRuntime;
    private readonly ILogger<AuthTokenHandler> _logger;

    public AuthTokenHandler(IJSRuntime jsRuntime, ILogger<AuthTokenHandler> logger)
    {
        _jsRuntime = jsRuntime;
        _logger = logger;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogWarning("=== AuthTokenHandler ejecutándose en el cliente ===");
            var token = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", "authToken");
            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                _logger.LogDebug("Token añadido a {Method} {Url}", request.Method, request.RequestUri);
            }
            else
            {
                _logger.LogWarning("No hay token en localStorage para {Method} {Url}", request.Method, request.RequestUri);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al leer token de localStorage");
        }

        return await base.SendAsync(request, cancellationToken);
    }
}