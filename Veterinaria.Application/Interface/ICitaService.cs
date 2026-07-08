using Veterinaria.Application.DTOs.Cita;

namespace Veterinaria.Application.Interface;

public interface ICitaService
{
    Task<CitaDto> SolicitarAsync(SolicitarCitaDto dto);
    Task<CitaDto> ConfirmarAsync(int id);
    Task<CitaDto> RechazarAsync(int id);
    Task<CitaDto> CancelarAsync(int id);
    Task<IEnumerable<CitaDto>> GetByClienteIdAsync(int clienteId);
    Task<IEnumerable<CitaDto>> GetByVeterinarioIdAsync(int veterinarioId);
    Task<IEnumerable<CitaDto>> GetPendientesByVeterinarioIdAsync(int veterinarioId);
}
