using AutoMapper;
using Veterinaria.Application.DTOs.Mascota;
using Veterinaria.Application.DTOs.Veterinaria;
using Veterinaria.Application.DTOs.Auth;
using Veterinaria.Application.DTOs.Consulta;
using Veterinaria.Application.DTOs.Notificacion;
using Veterinaria.Application.DTOs.Mensaje;
using Veterinaria.Application.DTOs.HistorialMedico;
using Veterinaria.Application.DTOs.Cita;
using Veterinaria.Application.DTOs.Medicamento;
using Veterinaria.Application.DTOs.Vacuna;
using Veterinaria.Application.DTOs.PesoHistorial;
using Veterinaria.Domain.Entities;

namespace Veterinaria.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // ===== DE ENTIDAD A DTO (para leer/mostrar) =====
        CreateMap<Mascota, MascotaDto>()
            // Mapeo directo de propiedades básicas
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Nombre, opt => opt.MapFrom(src => src.Nombre))
            .ForMember(dest => dest.Raza, opt => opt.MapFrom(src => src.Raza))
            .ForMember(dest => dest.Sexo, opt => opt.MapFrom(src => src.Sexo))
            .ForMember(dest => dest.Edad, opt => opt.MapFrom(src => src.Edad))
            .ForMember(dest => dest.Peso, opt => opt.MapFrom(src => src.Peso))
            .ForMember(dest => dest.ClienteId, opt => opt.MapFrom(src => src.ClienteId))
            .ForMember(dest => dest.EspecieId, opt => opt.MapFrom(src => src.EspecieId))

            // Propiedades calculadas de relaciones
            .ForMember(dest => dest.EspecieNombre,
                opt => opt.MapFrom(src => src.Especie != null ? src.Especie.Nombre : ""))
            .ForMember(dest => dest.ClienteNombre,
                opt => opt.MapFrom(src => src.Cliente != null && src.Cliente.User != null
                    ? $"{src.Cliente.User.Nombre} {src.Cliente.User.Apellido}"
                    : ""));

        // ===== DE DTO A ENTIDAD (para guardar/actualizar) =====
        CreateMap<MascotaDto, Mascota>()
            // Mapeo condicional del ID (solo si es para actualización)
            .ForMember(dest => dest.Id,
                opt => opt.MapFrom(src => src.Id > 0 ? src.Id : 0))

            // Mapeo directo de propiedades básicas
            .ForMember(dest => dest.Nombre, opt => opt.MapFrom(src => src.Nombre))
            .ForMember(dest => dest.Raza, opt => opt.MapFrom(src => src.Raza))
            .ForMember(dest => dest.Sexo, opt => opt.MapFrom(src => src.Sexo))
            .ForMember(dest => dest.Edad, opt => opt.MapFrom(src => src.Edad))
            .ForMember(dest => dest.Peso, opt => opt.MapFrom(src => src.Peso))
            .ForMember(dest => dest.ClienteId, opt => opt.MapFrom(src => src.ClienteId))
            .ForMember(dest => dest.EspecieId, opt => opt.MapFrom(src => src.EspecieId))

            // Ignorar propiedades de navegación (se manejan por ID)
            .ForMember(dest => dest.Cliente, opt => opt.Ignore())
            .ForMember(dest => dest.Especie, opt => opt.Ignore())
            .ForMember(dest => dest.Consultas, opt => opt.Ignore())
            .ForMember(dest => dest.HistorialesMedicos, opt => opt.Ignore());

        // User → UserDto
        CreateMap<User, UserDto>()
            .ForMember(dest => dest.Rol,
                opt => opt.MapFrom(src => src.Rol.ToString()))
            .ForMember(dest => dest.Nombre,
                opt => opt.MapFrom(src => $"{src.Nombre} {src.Apellido}"));

        // RegisterDto → User
        CreateMap<RegisterDto, User>()
            .ForMember(dest => dest.Email,
                opt => opt.MapFrom(src => src.Email.ToLower()))
            .ForMember(dest => dest.FechaRegistro,
                opt => opt.MapFrom(src => DateTime.UtcNow))
            .ForMember(dest => dest.Rol,
                opt => opt.Ignore()) // Se establecerá en el servicio
            .ForMember(dest => dest.Password,
                opt => opt.Ignore()) // Se establecerá en el servicio
            .ForMember(dest => dest.Id,
                opt => opt.Ignore())
            .ForMember(dest => dest.Cliente,
                opt => opt.Ignore())
            .ForMember(dest => dest.Veterinario,
                opt => opt.Ignore());

        CreateMap<UserDto, User>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Email, opt => opt.Ignore()) // No cambiamos email
            .ForMember(dest => dest.Rol, opt => opt.Ignore()) // No cambiamos rol
            .ForMember(dest => dest.FechaRegistro, opt => opt.Ignore()) // No cambiamos fecha
            .ForMember(dest => dest.Cliente, opt => opt.Ignore())
            .ForMember(dest => dest.Veterinario, opt => opt.Ignore());

        // Consulta → ConsultaDto
        CreateMap<Consulta, ConsultaDto>()
            .ForMember(dest => dest.MascotaNombre,
                opt => opt.MapFrom(src => src.Mascota != null ? src.Mascota.Nombre : ""))
            .ForMember(dest => dest.VeterinarioNombre,
                opt => opt.MapFrom(src =>
                    src.Veterinario != null && src.Veterinario.User != null
                        ? $"{src.Veterinario.User.Nombre} {src.Veterinario.User.Apellido}"
                        : ""))
            .ForMember(dest => dest.TipoConsultaNombre,
                opt => opt.MapFrom(src => src.TipoConsulta != null ? src.TipoConsulta.Nombre : ""))
            .ForMember(dest => dest.ClienteNombre,
                opt => opt.MapFrom(src =>
                    src.Mascota != null && src.Mascota.Cliente != null && src.Mascota.Cliente.User != null
                        ? $"{src.Mascota.Cliente.User.Nombre} {src.Mascota.Cliente.User.Apellido}"
                        : ""));

        CreateMap<ConsultaDto, Consulta>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Mascota, opt => opt.Ignore())
            .ForMember(dest => dest.Veterinario, opt => opt.Ignore())
            .ForMember(dest => dest.TipoConsulta, opt => opt.Ignore());
        CreateMap<Veterinario, VeterinariaDtos>()
            .ForMember(dest => dest.Especialidad,
            opt => opt.MapFrom(src => src.Especialidad != null ? src.Especialidad : ""))
            .ForMember(dest => dest.Activo,
            opt => opt.MapFrom(src => src.Activo))
            .ForMember(dest=>dest.VeterinarioNombre,
            opt=>opt.MapFrom(src=>src.User !=null ? src.User.Nombre:""));
        CreateMap<VeterinariaDtos, Veterinario>()
        .ForMember(dest => dest.Id, opt => opt.Ignore())
        .ForMember(dest=> dest.UserId,opt => opt.Ignore());

        CreateMap<Notificacion, NotificacionDto>()
            .ForMember(dest => dest.Tipo, opt => opt.MapFrom(src => src.Tipo.ToString()));

        CreateMap<Mensaje, MensajeDto>()
            .ForMember(dest => dest.RemitenteNombre,
                opt => opt.MapFrom(src => src.Remitente != null ? $"{src.Remitente.Nombre} {src.Remitente.Apellido}" : ""))
            .ForMember(dest => dest.DestinatarioNombre,
                opt => opt.MapFrom(src => src.Destinatario != null ? $"{src.Destinatario.Nombre} {src.Destinatario.Apellido}" : ""));

        CreateMap<HistorialMedico, HistorialMedicoDto>()
            .ForMember(dest => dest.MascotaNombre,
                opt => opt.MapFrom(src => src.Mascota != null ? src.Mascota.Nombre : ""));

        CreateMap<Cita, CitaDto>()
            .ForMember(dest => dest.MascotaNombre,
                opt => opt.MapFrom(src => src.Mascota != null ? src.Mascota.Nombre : ""))
            .ForMember(dest => dest.VeterinarioNombre,
                opt => opt.MapFrom(src => src.Veterinario != null && src.Veterinario.User != null
                    ? $"{src.Veterinario.User.Nombre} {src.Veterinario.User.Apellido}" : ""))
            .ForMember(dest => dest.ClienteNombre,
                opt => opt.MapFrom(src => src.Cliente != null && src.Cliente.User != null
                    ? $"{src.Cliente.User.Nombre} {src.Cliente.User.Apellido}" : ""));

        CreateMap<Medicamento, MedicamentoDto>();
        CreateMap<Vacuna, VacunaDto>();
        CreateMap<PesoHistorial, PesoHistorialDto>();

        // DTOs de creación - no mapeamos a entidad porque se crean manualmente en servicios
    }
}