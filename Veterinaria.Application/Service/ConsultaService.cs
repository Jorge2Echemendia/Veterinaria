using AutoMapper;
using Microsoft.Extensions.Logging;
using Veterinaria.Application.DTOs.Consulta;
using Veterinaria.Application.Interfaces;
using Veterinaria.Domain.Entities;
using Veterinaria.Domain.Interface;

namespace Veterinaria.Application.Services;

public class ConsultaService : IConsultaService
{
    private readonly IConsultaInterface _consultaRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<ConsultaService> _logger;

    public ConsultaService(
        IConsultaInterface consultaRepository,
        IMapper mapper,
        ILogger<ConsultaService> logger = null)
    {
        _consultaRepository = consultaRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<IEnumerable<ConsultaDto>> GetAllConsultasAsync()
    {
        try
        {
            _logger?.LogInformation("Obteniendo todas las consultas");
            var consultas = await _consultaRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<ConsultaDto>>(consultas);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error al obtener todas las consultas");
            throw new ApplicationException("Error al obtener las consultas", ex);
        }
    }

    public async Task<ConsultaDto?> GetConsultaByIdAsync(int id)
    {
        try
        {
            _logger?.LogInformation("Obteniendo consulta con ID: {Id}", id);
            
            if (id <= 0)
                throw new ArgumentException("El ID debe ser mayor a 0", nameof(id));
            
            var consulta = await _consultaRepository.GetByIdAsync(id);
            
            if (consulta == null)
            {
                _logger?.LogWarning("No se encontró consulta con ID: {Id}", id);
                return null;
            }
            
            return _mapper.Map<ConsultaDto>(consulta);
        }
        catch (ArgumentException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error al obtener consulta con ID: {Id}", id);
            throw new ApplicationException($"Error al obtener la consulta con ID {id}", ex);
        }
    }

    public async Task<IEnumerable<ConsultaDto>> GetConsultasByMascotaAsync(int mascotaId)
    {
        try
        {
            _logger?.LogInformation("Obteniendo consultas de la mascota ID: {MascotaId}", mascotaId);
            
            if (mascotaId <= 0)
                throw new ArgumentException("El ID de mascota debe ser mayor a 0", nameof(mascotaId));
            
            var consultas = await _consultaRepository.GetByMascotaIdAsync(mascotaId);
            return _mapper.Map<IEnumerable<ConsultaDto>>(consultas);
        }
        catch (ArgumentException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error al obtener consultas de la mascota ID: {MascotaId}", mascotaId);
            throw new ApplicationException($"Error al obtener consultas de la mascota {mascotaId}", ex);
        }
    }

    public async Task<IEnumerable<ConsultaDto>> GetConsultasByMascotaIdsAsync(List<int> mascotaIds)
    {
        try
        {
            _logger?.LogInformation("Obteniendo consultas de {Count} mascotas", mascotaIds.Count);
            var consultas = await _consultaRepository.GetByMascotaIdsAsync(mascotaIds);
            return _mapper.Map<IEnumerable<ConsultaDto>>(consultas);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error al obtener consultas por mascotas");
            throw new ApplicationException("Error al obtener consultas por mascotas", ex);
        }
    }

    public async Task<IEnumerable<ConsultaDto>> GetConsultasByVeterinarioAsync(int veterinarioId)
    {
        try
        {
            _logger?.LogInformation("Obteniendo consultas del veterinario ID: {VeterinarioId}", veterinarioId);
            
            if (veterinarioId <= 0)
                throw new ArgumentException("El ID de veterinario debe ser mayor a 0", nameof(veterinarioId));
            
            var consultas = await _consultaRepository.GetByVeterinarioIdAsync(veterinarioId);
            return _mapper.Map<IEnumerable<ConsultaDto>>(consultas);
        }
        catch (ArgumentException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error al obtener consultas del veterinario ID: {VeterinarioId}", veterinarioId);
            throw new ApplicationException($"Error al obtener consultas del veterinario {veterinarioId}", ex);
        }
    }

    public async Task<IEnumerable<ConsultaDto>> GetConsultasByTipoConsultaAsync(int tipoConsultaId)
    {
        try
        {
            _logger?.LogInformation("Obteniendo consultas del tipo ID: {TipoConsultaId}", tipoConsultaId);
            
            if (tipoConsultaId <= 0)
                throw new ArgumentException("El ID de tipo consulta debe ser mayor a 0", nameof(tipoConsultaId));
            
            var consultas = await _consultaRepository.GetByTipoConsultaIdAsync(tipoConsultaId);
            return _mapper.Map<IEnumerable<ConsultaDto>>(consultas);
        }
        catch (ArgumentException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error al obtener consultas del tipo ID: {TipoConsultaId}", tipoConsultaId);
            throw new ApplicationException($"Error al obtener consultas del tipo {tipoConsultaId}", ex);
        }
    }

    public async Task<ConsultaDto> CreateConsultaAsync(ConsultaDto crearConsultaDto)
    {
        try
        {
            _logger?.LogInformation("Creando nueva consulta para mascota de {ClienteNombre}", crearConsultaDto.ClienteNombre);
            
            // Validaciones de negocio
            ValidateConsulta(crearConsultaDto);
            
            var consulta = _mapper.Map<Consulta>(crearConsultaDto);
            
            await _consultaRepository.AddAsync(consulta);
            
            // Obtener la consulta recién creada con relaciones
            var consultaCreada = await _consultaRepository.GetByIdAsync(consulta.Id);
            
            _logger?.LogInformation("Consulta creada exitosamente con ID: {Id}", consulta.Id);
            
            return _mapper.Map<ConsultaDto>(consultaCreada!);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error al crear consulta para mascota: {ClienteNombre}", crearConsultaDto.ClienteNombre);
            throw new ApplicationException("Error al crear la consulta", ex);
        }
    }

    public async Task UpdateConsultaAsync(ConsultaDto consultaDto)
    {
        try
        {
            ValidateConsulta(consultaDto);
            
            var consultaExistente = await _consultaRepository.GetByIdAsync(consultaDto.Id);
            if (consultaExistente == null)
                throw new KeyNotFoundException($"No se encontró la consulta con {consultaDto.ClienteNombre}");
            
            consultaExistente.Fecha = consultaDto.Fecha;
            consultaExistente.Motivo = consultaDto.Motivo;
            consultaExistente.Diagnostico = consultaDto.Diagnostico;
            consultaExistente.Observaciones = consultaDto.Observaciones;
            consultaExistente.Tratamiento = consultaDto.Tratamiento;
            consultaExistente.Precio = consultaDto.Precio;
            consultaExistente.MascotaId = consultaDto.MascotaId;
            consultaExistente.VeterinarioId = consultaDto.VeterinarioId;
            consultaExistente.TipoConsultaId = consultaDto.TipoConsultaId;
            
            await _consultaRepository.UpdateAsync(consultaExistente);
            
            _logger?.LogInformation("Consulta ID: {ClienteNombre} actualizada exitosamente", consultaDto.ClienteNombre);
        }
        catch (KeyNotFoundException ex)
        {
            _logger?.LogWarning(ex, "Consulta no encontrada para actualización: {ClienteNombre}", consultaDto.ClienteNombre);
            throw;
        }
        catch (ArgumentException ex)
        {
            _logger?.LogWarning(ex, "Error de validación al actualizar consulta: {ClienteNombre}", consultaDto.ClienteNombre);
            throw;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error al actualizar consulta ID: {ClienteNombre}", consultaDto.ClienteNombre);
            throw new ApplicationException($"Error al actualizar la consulta de  {consultaDto.ClienteNombre}", ex);
        }
    }

    public async Task DeleteConsultaAsync(int id)
    {
        try
        {
            _logger?.LogInformation("Eliminando consulta ID: {Id}", id);
            
            if (id <= 0)
                throw new ArgumentException("El ID debe ser mayor a 0", nameof(id));
            
            // Verificar que existe
            var consulta = await _consultaRepository.GetByIdAsync(id);
            if (consulta == null)
                throw new KeyNotFoundException($"No se encontró la consulta con ID {id}");
            
            await _consultaRepository.DeleteAsync(id);
            
            _logger?.LogInformation("Consulta ID: {Id} eliminada exitosamente", id);
        }
        catch (KeyNotFoundException ex)
        {
            _logger?.LogWarning(ex, "Consulta no encontrada para eliminación: {Id}", id);
            throw;
        }
        catch (ArgumentException ex)
        {
            _logger?.LogWarning(ex, "Error de validación al eliminar consulta: {Id}", id);
            throw;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error al eliminar consulta ID: {Id}", id);
            throw new ApplicationException($"Error al eliminar la consulta con ID {id}", ex);
        }
    }

    private void ValidateConsulta(ConsultaDto consultaDto)
    {
        if (string.IsNullOrWhiteSpace(consultaDto.Motivo))
            throw new ArgumentException("El motivo es requerido");
        
        if (consultaDto.Precio < 0)
            throw new ArgumentException("El precio no puede ser negativo");
        
        if (consultaDto.MascotaId <= 0)
            throw new ArgumentException("Se requiere un ID de mascota válido");
        
        if (consultaDto.VeterinarioId <= 0)
            throw new ArgumentException("Se requiere un ID de veterinario válido");
        
        if (consultaDto.TipoConsultaId <= 0)
            throw new ArgumentException("Se requiere un ID de tipo de consulta válido");
        
        if (consultaDto.Fecha > DateTime.Now.AddDays(1))
            throw new ArgumentException("La fecha no puede ser muy futura");
    }
}