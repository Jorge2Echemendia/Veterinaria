// Veterinaria.Application/Services/MascotaService.cs
using AutoMapper;
using Microsoft.Extensions.Logging;
using Veterinaria.Application.DTOs.Mascota;
using Veterinaria.Application.Interface;
using Veterinaria.Domain.Entities;
using Veterinaria.Domain.Repositories;

namespace Veterinaria.Application.Services;

public class MascotaService : IMascotaService
{
    private readonly IMascotaInterface _mascotaRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<MascotaService> _logger;

    public MascotaService(
        IMascotaInterface mascotaRepository,
        IMapper mapper,
        ILogger<MascotaService> logger = null)
    {
        _mascotaRepository = mascotaRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<IEnumerable<MascotaDto>> GetAllMascotasAsync()
    {
        try
        {
            _logger?.LogInformation("Obteniendo todas las mascotas");

            var mascotas = await _mascotaRepository.GetAllAsync();


            if (mascotas == null || !mascotas.Any())
            {
                _logger?.LogInformation("No se encontraron mascotas");
                return new List<MascotaDto>();
            }

            return _mapper.Map<IEnumerable<MascotaDto>>(mascotas);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error al obtener todas las mascotas");
            throw new ApplicationException("Error al obtener las mascotas", ex);
        }
    }

    public async Task<MascotaDto?> GetMascotaByIdAsync(int id)
    {
        try
        {
            _logger?.LogInformation("Obteniendo mascota con ID: {Id}", id);

            if (id <= 0)
            {
                throw new ArgumentException("El ID debe ser mayor a 0", nameof(id));
            }

            var mascota = await _mascotaRepository.GetByIdAsync(id);

            if (mascota == null)
            {
                _logger?.LogWarning("No se encontró mascota con ID: {Id}", id);
                return null;
            }

            return _mapper.Map<MascotaDto>(mascota);
        }
        catch (ArgumentException)
        {
            throw; // Re-lanzar excepciones de validación
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error al obtener mascota con ID: {Id}", id);
            throw new ApplicationException($"Error al obtener la mascota con ID {id}", ex);
        }
    }

    public async Task<MascotaDto> CreateMascotaAsync(MascotaDto mascotaDto)
    {
        try
        {
            _logger?.LogInformation("Creando nueva mascota: {Nombre}", mascotaDto.Nombre);


            ValidateMascotaForCreation(mascotaDto);

            CleanReadOnlyProperties( mascotaDto);


            var mascota = _mapper.Map<Mascota>(mascotaDto);


            await _mascotaRepository.AddAsync(mascota);


            var mascotaCreada = await _mascotaRepository.GetByIdAsync(mascota.Id);


            var resultado = _mapper.Map<MascotaDto>(mascotaCreada);

            _logger?.LogInformation("Mascota creada exitosamente con ID: {Id}", resultado.Id);

            return resultado;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error al crear mascota: {Nombre}", mascotaDto.Nombre);
            throw new ApplicationException("Error al crear la mascota", ex);
        }
    }

    public async Task UpdateMascotaAsync(int id, MascotaDto mascotaDto)
    {
        try
        {
            _logger?.LogInformation("Actualizando mascota ID: {Id}", id);

            // Validar que el ID coincida
            if (id != mascotaDto.Id && mascotaDto.Id != 0)
            {
                throw new ArgumentException("El ID en la ruta no coincide con el ID en el cuerpo");
            }

            mascotaDto.Id = id;

            ValidateMascotaForUpdate(mascotaDto);

            CleanReadOnlyProperties(mascotaDto);

            // Verificar que la mascota existe
            var mascotaExistente = await _mascotaRepository.GetByIdAsync(id);
            if (mascotaExistente == null)
            {
                throw new KeyNotFoundException($"No se encontró la mascota con ID {id}");
            }

            // Mapear propiedades actualizables
            _mapper.Map(mascotaDto, mascotaExistente);


            // Guardar cambios
            await _mascotaRepository.UpdateAsync(mascotaExistente);

            _logger?.LogInformation("Mascota ID: {Id} actualizada exitosamente", id);
        }
        catch (KeyNotFoundException ex)
        {
            _logger?.LogWarning(ex, "Mascota no encontrada para actualización: {Id}", id);
            throw;
        }
        catch (ArgumentException ex)
        {
            _logger?.LogWarning(ex, "Error de validación al actualizar mascota: {Id}", id);
            throw;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error al actualizar mascota ID: {Id}", id);
            throw new ApplicationException($"Error al actualizar la mascota con ID {id}", ex);
        }
    }

    public async Task DeleteMascotaAsync(int id)
    {
        try
        {
            _logger?.LogInformation("Eliminando mascota ID: {Id}", id);

            if (id <= 0)
            {
                throw new ArgumentException("El ID debe ser mayor a 0", nameof(id));
            }

            // Verificar que la mascota existe
            var mascota = await _mascotaRepository.GetByIdAsync(id);
            if (mascota == null)
            {
                throw new KeyNotFoundException($"No se encontró la mascota con ID {id}");
            }

            // Verificar si tiene consultas activas (lógica de negocio opcional)
            if (mascota.Consultas != null && mascota.Consultas.Any())
            {
                var consultasRecientes = mascota.Consultas
                    .Where(c => c.Fecha >= DateTime.Now.AddMonths(-3))
                    .Count();

                if (consultasRecientes > 0)
                {
                    _logger?.LogWarning("La mascota ID: {Id} tiene consultas recientes", id);
                    // Podrías lanzar una excepción aquí si no quieres eliminar
                }
            }

            await _mascotaRepository.DeleteAsync(id);

            _logger?.LogInformation("Mascota ID: {Id} eliminada exitosamente", id);
        }
        catch (KeyNotFoundException ex)
        {
            _logger?.LogWarning(ex, "Mascota no encontrada para eliminación: {Id}", id);
            throw;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error al eliminar mascota ID: {Id}", id);
            throw new ApplicationException($"Error al eliminar la mascota con ID {id}", ex);
        }
    }

    public async Task<IEnumerable<MascotaDto>> GetMascotasByClienteAsync(int clienteId)
    {
        try
        {
            _logger?.LogInformation("Obteniendo mascotas del cliente ID: {ClienteId}", clienteId);

            if (clienteId <= 0)
            {
                throw new ArgumentException("El ID del cliente debe ser mayor a 0", nameof(clienteId));
            }

            var mascotas = await _mascotaRepository.GetByClient(clienteId);

            if (mascotas == null || !mascotas.Any())
            {
                _logger?.LogInformation("No se encontraron mascotas para el cliente ID: {ClienteId}", clienteId);
                return new List<MascotaDto>();
            }

            return _mapper.Map<IEnumerable<MascotaDto>>(mascotas);
        }
        catch (ArgumentException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error al obtener mascotas del cliente ID: {ClienteId}", clienteId);
            throw new ApplicationException($"Error al obtener mascotas del cliente {clienteId}", ex);
        }
    }


    private void ValidateMascotaForCreation(MascotaDto mascotaDto)
    {
        // Validar que el ID sea 0 para creación
        if (mascotaDto.Id != 0)
        {
            throw new ArgumentException("Para crear una nueva mascota, el ID debe ser 0 o no enviarse");
        }

        ValidateMascotaCommon(mascotaDto);
    }

    private void ValidateMascotaForUpdate(MascotaDto mascotaDto)
    {
        // Validar que tenga ID para actualización
        if (mascotaDto.Id <= 0)
        {
            throw new ArgumentException("Para actualizar, se requiere un ID válido");
        }

        ValidateMascotaCommon(mascotaDto);
    }

    private void ValidateMascotaCommon(MascotaDto mascotaDto)
    {
        if (string.IsNullOrWhiteSpace(mascotaDto.Nombre))
        {
            throw new ArgumentException("El nombre es requerido");
        }

        if (mascotaDto.ClienteId <= 0)
        {
            throw new ArgumentException("Se requiere un ID de cliente válido");
        }

        if (mascotaDto.EspecieId <= 0)
        {
            throw new ArgumentException("Se requiere un ID de especie válido");
        }

        if (mascotaDto.Peso <= 0)
        {
            throw new ArgumentException("El peso debe ser mayor a 0");
        }

        // Validar sexo (M o F)
        if (mascotaDto.Sexo != "M" && mascotaDto.Sexo != "F")
        {
            throw new ArgumentException("El sexo debe ser 'M' o 'F'");
        }
    }

    private void CleanReadOnlyProperties(MascotaDto mascotaDto)
    {
        mascotaDto.EspecieNombre = null;
        mascotaDto.ClienteNombre = null;
        mascotaDto.FechaCreacion = default;
    }
}