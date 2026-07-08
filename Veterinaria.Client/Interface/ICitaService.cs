using Veterinaria.Application.DTOs.Cita;

namespace Veterinaria.Client.Interface;

public interface ICitaServiceApi
{
    Task<List<CitaDto>> GetMisCitasAsync();
    Task<List<CitaDto>> GetCitasVeterinarioAsync();
    Task<List<CitaDto>> GetPendientesAsync();
    Task<CitaDto?> SolicitarAsync(SolicitarCitaDto dto);
    Task<CitaDto?> ConfirmarAsync(int id);
    Task<CitaDto?> RechazarAsync(int id);
    Task<CitaDto?> CancelarAsync(int id);
}
