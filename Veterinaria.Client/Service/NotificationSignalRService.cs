using Microsoft.AspNetCore.SignalR.Client;
using Veterinaria.Application.DTOs.Notificacion;

namespace Veterinaria.Client.Service;

public class NotificationSignalRService : IAsyncDisposable
{
    private HubConnection? _hubConnection;
    private readonly string _hubUrl;
    private readonly ILogger<NotificationSignalRService> _logger;
    private string? _currentToken;
    public event Action<NotificacionDto>? OnNotificationReceived;

    public NotificationSignalRService(IConfiguration configuration, ILogger<NotificationSignalRService> logger)
    {
        var apiBaseUrl = configuration["ApiBaseUrl"] ?? "https://localhost:5237";
        _hubUrl = configuration["HubUrl"]
            ?? $"{apiBaseUrl.TrimEnd('/')}/hubs/notificaciones";
        _logger = logger;
    }

    public async Task StartAsync(string token)
    {
        _currentToken = token;

        if (string.IsNullOrEmpty(token))
            return;

        if (_hubConnection != null && _hubConnection.State == HubConnectionState.Connected)
            return;

        try
        {
            _hubConnection = new HubConnectionBuilder()
                .WithUrl(_hubUrl, options =>
                {
                    options.AccessTokenProvider = () => Task.FromResult<string?>(_currentToken);
                })
                .WithAutomaticReconnect()
                .Build();

            _hubConnection.On<NotificacionDto>("RecibirNotificacion", notificacion =>
            {
                OnNotificationReceived?.Invoke(notificacion);
            });

            await _hubConnection.StartAsync();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "No se pudo conectar al hub de notificaciones");
        }
    }

    public async Task StopAsync()
    {
        if (_hubConnection != null)
        {
            try
            {
                await _hubConnection.StopAsync();
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "Error al detener la conexión de notificaciones");
            }
            await _hubConnection.DisposeAsync();
            _hubConnection = null;
        }
    }

    public async ValueTask DisposeAsync()
    {
        await StopAsync();
    }
}
