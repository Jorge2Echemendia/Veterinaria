using Veterinaria.Application.DTOs.Mensaje;

namespace Veterinaria.Client.Interface;

public interface IMensajeServiceApi
{
    Task<List<MensajeDto>> GetMensajesClienteAsync();
    Task<List<MensajeDto>> GetMensajesVeterinarioAsync();
    Task<MensajeDto?> GetByIdAsync(int id);
    Task<MensajeDto?> EnviarAsync(EnviarMensajeRequest request);
    Task<MensajeDto?> ResponderAsync(int id, string respuesta);
}
