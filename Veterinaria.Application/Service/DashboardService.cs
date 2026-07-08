using AutoMapper;
using Veterinaria.Application.DTOs.Dashboard;
using Veterinaria.Application.Interface;
using Veterinaria.Domain.Interface;
using Veterinaria.Domain.Repositories;

namespace Veterinaria.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly ICitaInterface _citaRepository;
    private readonly IConsultaInterface _consultaRepository;
    private readonly IMascotaInterface _mascotaRepository;
    private readonly IMensajeInterface _mensajeRepository;
    private readonly IMapper _mapper;

    public DashboardService(ICitaInterface citaRepository, IConsultaInterface consultaRepository,
        IMascotaInterface mascotaRepository, IMensajeInterface mensajeRepository, IMapper mapper)
    {
        _citaRepository = citaRepository;
        _consultaRepository = consultaRepository;
        _mascotaRepository = mascotaRepository;
        _mensajeRepository = mensajeRepository;
        _mapper = mapper;
    }

    public async Task<DashboardClienteDto> GetDashboardClienteAsync(int clienteId)
    {
        var mascotas = await _mascotaRepository.GetByClient(clienteId);
        var mascotaIds = mascotas.Select(m => m.Id).ToList();
        var citas = await _citaRepository.GetByClienteIdAsync(clienteId);
        var consultas = await _consultaRepository.GetByMascotaIdsAsync(mascotaIds);

        return new DashboardClienteDto
        {
            MascotasCount = mascotas.Count(),
            ProximasCitasCount = citas.Count(c => c.Estado == "Confirmada"),
            ConsultasRecientesCount = consultas.Count(),
            MensajesNoLeidosCount = 0,
            Mascotas = _mapper.Map<List<DTOs.Mascota.MascotaDto>>(mascotas),
            ProximasCitas = _mapper.Map<List<DTOs.Cita.CitaDto>>(citas.Where(c => c.Estado == "Confirmada")),
            ConsultasRecientes = _mapper.Map<List<DTOs.Consulta.ConsultaDto>>(consultas.Take(5))
        };
    }

    public async Task<DashboardVeterinarioDto> GetDashboardVeterinarioAsync(int veterinarioId)
    {
        var citasPendientes = await _citaRepository.GetPendientesByVeterinarioIdAsync(veterinarioId);
        var consultas = await _consultaRepository.GetByVeterinarioIdAsync(veterinarioId);
        var consultasHoy = consultas.Where(c => c.Fecha.Date == DateTime.UtcNow.Date);

        return new DashboardVeterinarioDto
        {
            CitasPendientesCount = citasPendientes.Count(),
            ConsultasHoyCount = consultasHoy.Count(),
            MensajesNoLeidosCount = 0,
            MascotasAtendidasCount = consultas.Select(c => c.MascotaId).Distinct().Count(),
            CitasPendientes = _mapper.Map<List<DTOs.Cita.CitaDto>>(citasPendientes),
            ConsultasRecientes = _mapper.Map<List<DTOs.Consulta.ConsultaDto>>(consultas.Take(5))
        };
    }
}
