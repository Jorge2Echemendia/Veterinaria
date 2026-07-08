using Veterinaria.Application.DTOs.Cita;
using Veterinaria.Application.DTOs.Consulta;
using Veterinaria.Application.DTOs.Mascota;
using Veterinaria.Application.DTOs.Mensaje;

namespace Veterinaria.Application.DTOs.Dashboard;

public class DashboardClienteDto
{
    public int MascotasCount { get; set; }
    public int ProximasCitasCount { get; set; }
    public int ConsultasRecientesCount { get; set; }
    public int MensajesNoLeidosCount { get; set; }
    public List<CitaDto>? ProximasCitas { get; set; }
    public List<ConsultaDto>? ConsultasRecientes { get; set; }
    public List<MascotaDto>? Mascotas { get; set; }
}

public class DashboardVeterinarioDto
{
    public int CitasPendientesCount { get; set; }
    public int ConsultasHoyCount { get; set; }
    public int MensajesNoLeidosCount { get; set; }
    public int MascotasAtendidasCount { get; set; }
    public List<CitaDto>? CitasPendientes { get; set; }
    public List<ConsultaDto>? ConsultasRecientes { get; set; }
}
