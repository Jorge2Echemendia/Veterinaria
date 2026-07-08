using Veterinaria.Application.DTOs.Mensaje;

namespace Veterinaria.Application.Interface;

public interface IMensajeService
{
    Task<IEnumerable<MensajeDto>> GetMensajesClienteAsync(int userId);
    Task<IEnumerable<MensajeDto>> GetMensajesVeterinarioAsync(int veterinarioUserId);
    Task<MensajeDto?> GetByIdAsync(int id);
    Task<MensajeDto> EnviarAsync(EnviarMensajeRequest request, int remitenteId);
    Task<MensajeDto> ResponderAsync(int id, string respuesta, int veterinarioUserId);
}
