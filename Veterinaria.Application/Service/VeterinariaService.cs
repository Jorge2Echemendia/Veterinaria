using System.Collections;
using AutoMapper;
using Microsoft.Extensions.Logging;
using Veterinaria.Application.Interface;
using Veterinaria.Application.Services;
using Veterinaria.Domain.Entities;
using Veterinaria.Application.DTOs.Veterinaria;
using Veterinaria.Domain.Interface;
using Veterinaria.Domain.Repositories;

namespace Veterinaria.Application.Services;

public class VeterinariaService : IVeterinariaService
{
    public readonly IVeterinarioInterface _veterinarioRepository;
    public readonly IMapper _mapper;

    public readonly ILogger<MascotaService> _logger;

    public readonly IUsersInterface _usersInterface;

    public VeterinariaService(IVeterinarioInterface veterinarioRepository, IMapper mapper, ILogger<MascotaService> logger, IUsersInterface usersInterface)
    {
        _veterinarioRepository = veterinarioRepository;
        _mapper = mapper;
        _logger = logger;
        _usersInterface = usersInterface;
    }
    public async Task<VeterinariaDtos> AddVeterinariaAsync(VeterinariaDtos veterinario)
    {
        try
        {
            _logger?.LogInformation("Creando nuevo veterinario:{VeterinarioNombre}", veterinario!.VeterinarioNombre);

            var veterinaria = _mapper.Map<Veterinario>(veterinario);

            await _veterinarioRepository.AddAsync(veterinaria);
            var veterinariaCreada = await _veterinarioRepository.GetByIdAsync(veterinaria.Id);

            _logger?.LogInformation("Veterinario creada exitosamente con nombre: {VeterinarioNombre}", veterinario!.VeterinarioNombre);

            return _mapper.Map<VeterinariaDtos>(veterinariaCreada!);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error al crear consulta para veterinario:{VeterinarioNombre}", veterinario!.VeterinarioNombre);
            throw new ApplicationException("Error al crear veterinario");
        }
    }

    public async Task DeleteVeterinariaAsync(int id)
    {
        try
        {
            _logger?.LogInformation("Eliminando veterinario ID: {Id}", id);

            if (id <= 0)
                throw new ArgumentException("El ID debe ser mayor a 0", nameof(id));

            // Verificar que existe
            var veterinario = await _veterinarioRepository.GetByIdAsync(id);
            if (veterinario == null)
                throw new KeyNotFoundException($"No se encontró la veterinario con ID {id}");

            await _veterinarioRepository.DeleteAsync(id);

            _logger?.LogInformation("Veterinario ID: {Id} eliminada exitosamente", id);

        }
        catch (KeyNotFoundException ex)
        {
            _logger?.LogWarning(ex, "Veterinario no encontrada para eliminación: {Id}", id);
            throw;
        }
        catch (ArgumentException ex)
        {
            _logger?.LogWarning(ex, "Error de validación al eliminar veterinario: {Id}", id);
            throw;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error al eliminar veterinario ID: {Id}", id);
            throw new ApplicationException($"Error al eliminar la veterinario con ID {id}", ex);
        }
        ;
    }

    public Task<bool> ExistsVeterinariaAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<IEnumerable<VeterinariaDtos>> GetAllVeterinariaAsync()
    {
        try
        {
            _logger.LogInformation("Obteniendo todos los veterinarios");
            var veterinarios = await _veterinarioRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<VeterinariaDtos>>(veterinarios);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Errorm al obtener todos veterinarios");
            throw new ApplicationException("Errorm al obtener todos veterinarios", ex);
        }
    }

    public async Task<VeterinariaDtos?> GetByIdVeterinariaAsync(int id)
    {
        try
        {
            _logger?.LogInformation("Obteniendo veterinario con ID: {Id}", id);

            if (id <= 0)
                throw new ArgumentException("El ID debe ser mayor a 0", nameof(id));

            var veterinario = await _veterinarioRepository.GetByIdAsync(id);

            if (veterinario == null)
            {
                _logger?.LogWarning("No se encontró veterinario con ID: {Id}", id);
                return null;
            }

            return _mapper.Map<VeterinariaDtos>(veterinario);
        }
        catch (ArgumentException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error al obtener veterinario con ID: {Id}", id);
            throw new ApplicationException($"Error al obtener la veterinario con ID {id}", ex);
        }
    }

    public async Task<VeterinariaDtos?> GetByUserIdVeterinariaAsync(int userId)
    {
        try
        {
            _logger?.LogInformation("Obteniendo veterinario con ID de usuario: {userId}", userId);

            if (userId <= 0)
                throw new ArgumentException("El ID debe ser mayor a 0", nameof(userId));

            var veterinario = await _veterinarioRepository.GetByUserIdAsync(userId);

            if (veterinario == null)
            {
                _logger?.LogWarning("No se encontró veterinario con ID: {userId}", userId);
                return null;
            }

            return _mapper.Map<VeterinariaDtos>(veterinario);
        }
        catch (ArgumentException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error al obtener veterinario con ID: {userId}", userId);
            throw new ApplicationException($"Error al obtener al veterinario con ID {userId}", ex);
        }
    }

    public async Task UpdateVeterinariaAsync(VeterinariaDtos veterinario)
    {
        try
        {

            var veterinarioExistente = await _veterinarioRepository.GetByIdAsync(veterinario.Id);
            if (veterinarioExistente == null)
                throw new KeyNotFoundException($"No se encontró la consulta con {veterinario.VeterinarioNombre}");

            veterinarioExistente.Activo = veterinario.Activo;
            veterinarioExistente.Especialidad = veterinario.Especialidad;

            await _veterinarioRepository.UpdateAsync(veterinarioExistente);

            _logger?.LogInformation("Consulta ID: {VeterinarioNombre} actualizada exitosamente", veterinario.VeterinarioNombre);
        }
        catch (KeyNotFoundException ex)
        {
            _logger?.LogWarning(ex, "Consulta no encontrada para actualización: {VeterinarioNombre}", veterinario.VeterinarioNombre);
            throw;
        }
        catch (ArgumentException ex)
        {
            _logger?.LogWarning(ex, "Error de validación al actualizar consulta: {VeterinarioNombre}", veterinario.VeterinarioNombre);
            throw;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error al actualizar consulta ID: {VeterinarioNombre}",veterinario.VeterinarioNombre);
            throw new ApplicationException($"Error al actualizar la consulta de  {veterinario.VeterinarioNombre}", ex);
        }
    }
}