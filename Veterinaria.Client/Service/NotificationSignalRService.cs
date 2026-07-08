using Microsoft.AspNetCore.SignalR.Client;
using Veterinaria.Application.DTOs.Notificacion;

namespace Veterinaria.Client.Service;

public class NotificationSignalRService : IAsyncDisposable
{
    private HubConnection? _hubConnection;
    private readonly string _hubUrl;
    private string? _currentToken;
    public event Action<NotificacionDto>? OnNotificationReceived;

    public NotificationSignalRService(IConfiguration configuration)
    {
        _hubUrl = "https://localhost:5237/hubs/notificaciones";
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
            Console.Error.WriteLine($"Error al conectar SignalR: {ex.Message}");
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
            catch { }
            await _hubConnection.DisposeAsync();
            _hubConnection = null;
        }
    }

    public async ValueTask DisposeAsync()
    {
        await StopAsync();
    }
}
