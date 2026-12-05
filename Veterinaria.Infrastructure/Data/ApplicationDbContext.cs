      // Infrastructure/Data/ApplicationDbContext.cs
      using Microsoft.EntityFrameworkCore;
      using Veterinaria.Domain.Entities;
      using System.Reflection;

      namespace Veterinaria.Infrastructure.Data;

      public class ApplicationDbContext : DbContext
      {
            public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
            {
            }

            // DbSets

            public DbSet<User> Users => Set<User>();
            public DbSet<Mascota> Mascotas => Set<Mascota>();
            public DbSet<Cliente> Clientes => Set<Cliente>();
            public DbSet<Consulta> Consultas => Set<Consulta>();
            public DbSet<Veterinario> Veterinarios => Set<Veterinario>();
            public DbSet<Especie> Especies => Set<Especie>();
            public DbSet<HistorialMedico> HistorialesMedicos => Set<HistorialMedico>(); // Faltaba
            public DbSet<TipoConsulta> TiposConsulta => Set<TipoConsulta>();
            public DbSet<Notificacion> Notificaciones => Set<Notificacion>();
            public DbSet<Mensaje> Mensajes => Set<Mensaje>(); // Faltaba
            public DbSet<Cita> Citas => Set<Cita>();
            public DbSet<Medicamento> Medicamentos => Set<Medicamento>();
            public DbSet<Vacuna> Vacunas => Set<Vacuna>();
            public DbSet<PesoHistorial> PesosHistorial => Set<PesoHistorial>();

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                  base.OnModelCreating(modelBuilder);

                  modelBuilder.Entity<User>(entity =>
                  {
                        entity.HasIndex(v => v.Email)
                              .IsUnique();

                        entity.Property(v => v.Nombre)
                              .IsRequired()
                              .HasMaxLength(100);

                        entity.Property(v => v.Apellido)
                              .IsRequired()
                              .HasMaxLength(100);

                        entity.Property(v => v.Email)
                              .HasMaxLength(150);

                        entity.HasIndex(c => c.Telefono);

                        entity.Property(c => c.Telefono)
                              .HasMaxLength(20);

                        entity.Property(c => c.FechaRegistro)
                              .HasDefaultValueSql("CURRENT_TIMESTAMP");

                  });

                  // ========== ESPECIE ==========
                  modelBuilder.Entity<Especie>(entity =>
                  {
                        entity.HasIndex(e => e.Nombre)
                        .IsUnique();

                        entity.Property(e => e.Nombre)
                        .IsRequired()
                        .HasMaxLength(50);
                  });

                  // ========== MASCOTA ==========
                  modelBuilder.Entity<Mascota>(entity =>
                  {
                        entity.HasIndex(m => m.Nombre);
                        entity.HasIndex(m => new { m.ClienteId, m.Nombre });

                        entity.Property(m => m.Nombre)
                        .IsRequired()
                        .HasMaxLength(100);

                        entity.Property(m => m.Raza)
                        .HasMaxLength(100);

                        entity.Property(m => m.Sexo)
                        .HasMaxLength(1)
                        .IsRequired();

                        entity.Property(m => m.Peso)
                        .HasColumnType("decimal(5,2)");

                        entity.Property(m => m.Edad)
                        .HasMaxLength(2);
                  });

                  // ========== HISTORIAL MÉDICO ==========
                  modelBuilder.Entity<HistorialMedico>(entity =>
                  {
                        entity.HasIndex(h => h.MascotaId);
                        entity.HasIndex(h => h.Fecha);
                        entity.HasIndex(h => h.Tipo);

                        entity.Property(h => h.Tipo)
                        .IsRequired()
                        .HasMaxLength(50);

                        entity.Property(h => h.Descripcion)
                        .HasColumnType("text");

                        entity.Property(h => h.ArchivoUrl)
                        .HasMaxLength(500);

                        entity.Property(h => h.Fecha)
                        .HasDefaultValueSql("CURRENT_TIMESTAMP");
                  });

                  // ========== TIPO CONSULTA ==========
                  modelBuilder.Entity<TipoConsulta>(entity =>
                  {
                        entity.HasIndex(t => t.Nombre)
                        .IsUnique();

                        entity.Property(t => t.Nombre)
                        .IsRequired()
                        .HasMaxLength(100);
                  });

                  // ========== VETERINARIO ==========
                  modelBuilder.Entity<Veterinario>(entity =>
                  {
                        entity.Property(v => v.Especialidad)
                        .HasMaxLength(100);

                        entity.Property(v => v.Activo)
                        .HasDefaultValue(true);
                  });

                  // ========== CONSULTA ==========
                  modelBuilder.Entity<Consulta>(entity =>
                  {
                        entity.HasIndex(c => c.Fecha);
                        entity.HasIndex(c => c.MascotaId);
                        entity.HasIndex(c => c.VeterinarioId);
                        entity.HasIndex(c => c.TipoConsultaId);

                        entity.Property(c => c.Motivo)
                        .IsRequired()
                        .HasMaxLength(500);

                        entity.Property(c => c.Diagnostico)
                        .HasColumnType("text");

                        entity.Property(c => c.Tratamiento)
                        .HasColumnType("text");

                        entity.Property(c => c.Observaciones)
                        .HasColumnType("text");

                        entity.Property(c => c.Precio)
                        .HasColumnType("decimal(10,2)");

                        entity.Property(c => c.Fecha)
                        .HasDefaultValueSql("CURRENT_TIMESTAMP");
                  });

                  // ========== RELACIONES ==========

                  // User: Clientes (1 a 1)
                  modelBuilder.Entity<User>()
                  .HasOne(u => u.Cliente)
                  .WithOne(c => c.User)
                  .HasForeignKey<Cliente>(c => c.UserId);

                  // User : Veterinario (1 a 1)
                  modelBuilder.Entity<User>()
                  .HasOne(u => u.Veterinario)
                  .WithOne(c => c.User)
                  .HasForeignKey<Veterinario>(c => c.UserId);

                  // Cliente -> Mascotas (1 a muchos)
                  modelBuilder.Entity<Cliente>()
                  .HasMany(c => c.Mascotas)
                  .WithOne(m => m.Cliente)
                  .HasForeignKey(m => m.ClienteId)
                  .OnDelete(DeleteBehavior.Cascade);

                  // Especie -> Mascotas (1 a muchos)
                  modelBuilder.Entity<Mascota>()
                  .HasOne(m => m.Especie)
                  .WithMany(e => e.Mascotas)
                  .HasForeignKey(m => m.EspecieId)
                  .OnDelete(DeleteBehavior.Restrict);

                  // Mascota -> HistorialMedico (1 a muchos)
                  modelBuilder.Entity<Mascota>()
                  .HasMany(m => m.HistorialesMedicos)
                  .WithOne(h => h.Mascota)
                  .HasForeignKey(h => h.MascotaId)
                  .OnDelete(DeleteBehavior.Cascade);

                  // Mascota -> Consultas (1 a muchos)
                  modelBuilder.Entity<Mascota>()
                  .HasMany(m => m.Consultas)
                  .WithOne(c => c.Mascota)
                  .HasForeignKey(c => c.MascotaId)
                  .OnDelete(DeleteBehavior.Cascade);

                  // Veterinario -> Consultas (1 a muchos)
                  modelBuilder.Entity<Veterinario>()
                  .HasMany(v => v.Consultas)
                  .WithOne(c => c.Veterinario)
                  .HasForeignKey(c => c.VeterinarioId)
                  .OnDelete(DeleteBehavior.Restrict);

                  // TipoConsulta -> Consultas (1 a muchos)
                  modelBuilder.Entity<TipoConsulta>()
                  .HasMany(t => t.Consultas)
                  .WithOne(c => c.TipoConsulta)
                  .HasForeignKey(c => c.TipoConsultaId)
                  .OnDelete(DeleteBehavior.Restrict);

                  // ========== CITA ==========
            modelBuilder.Entity<Cita>(entity =>
            {
                entity.HasIndex(c => c.VeterinarioId);
                entity.HasIndex(c => c.ClienteId);
                entity.HasIndex(c => c.Estado);
                entity.Property(c => c.Motivo).IsRequired().HasMaxLength(500);
                entity.Property(c => c.Estado).HasMaxLength(50).HasDefaultValue("Pendiente");
                entity.Property(c => c.NotasVeterinario).HasColumnType("text");
                entity.Property(c => c.FechaCreacion).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.HasOne(c => c.Mascota).WithMany().HasForeignKey(c => c.MascotaId).OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(c => c.Veterinario).WithMany().HasForeignKey(c => c.VeterinarioId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(c => c.Cliente).WithMany().HasForeignKey(c => c.ClienteId).OnDelete(DeleteBehavior.Restrict);
            });

            // ========== MEDICAMENTO ==========
            modelBuilder.Entity<Medicamento>(entity =>
            {
                entity.Property(m => m.Nombre).IsRequired().HasMaxLength(200);
                entity.Property(m => m.Dosis).IsRequired().HasMaxLength(100);
                entity.Property(m => m.Frecuencia).IsRequired().HasMaxLength(100);
                entity.Property(m => m.Duracion).IsRequired().HasMaxLength(100);
                entity.Property(m => m.Instrucciones).HasMaxLength(500);
                entity.HasOne(m => m.Consulta).WithMany(c => c.Medicamentos).HasForeignKey(m => m.ConsultaId).OnDelete(DeleteBehavior.Cascade);
            });

            // ========== VACUNA ==========
            modelBuilder.Entity<Vacuna>(entity =>
            {
                entity.Property(v => v.Nombre).IsRequired().HasMaxLength(200);
                entity.Property(v => v.Lote).HasMaxLength(100);
                entity.Property(v => v.Veterinario).HasMaxLength(200);
                entity.HasOne(v => v.Mascota).WithMany().HasForeignKey(v => v.MascotaId).OnDelete(DeleteBehavior.Cascade);
            });

            // ========== PESO HISTORIAL ==========
            modelBuilder.Entity<PesoHistorial>(entity =>
            {
                entity.Property(p => p.Peso).HasColumnType("decimal(5,2)");
                entity.Property(p => p.Notas).HasMaxLength(500);
                entity.HasOne(p => p.Mascota).WithMany().HasForeignKey(p => p.MascotaId).OnDelete(DeleteBehavior.Cascade);
            });

            // ========== CONSULTA (modificaciones) ==========
            modelBuilder.Entity<Consulta>(entity =>
            {
                entity.Property(c => c.Estado).HasMaxLength(50).HasDefaultValue("Completada");
                entity.HasOne(c => c.Cita).WithMany().HasForeignKey(c => c.CitaId).OnDelete(DeleteBehavior.SetNull);
                entity.HasMany(c => c.Medicamentos).WithOne(m => m.Consulta).HasForeignKey(m => m.ConsultaId);
            });

            // ========== NOTIFICACION ==========
            modelBuilder.Entity<Notificacion>(entity =>
            {
                entity.HasIndex(n => n.UsuarioId);
                entity.HasIndex(n => n.Leida);
                entity.Property(n => n.Mensaje).IsRequired().HasMaxLength(500);
                entity.Property(n => n.FechaCreacion).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.HasOne(n => n.Usuario)
                    .WithMany()
                    .HasForeignKey(n => n.UsuarioId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ========== MENSAJE ==========
            modelBuilder.Entity<Mensaje>(entity =>
            {
                entity.HasIndex(m => m.RemitenteId);
                entity.HasIndex(m => m.DestinatarioId);
                entity.Property(m => m.MensajeTexto).IsRequired().HasMaxLength(1000);
                entity.Property(m => m.Respuesta).HasMaxLength(1000);
                entity.Property(m => m.TipoConsulta).HasMaxLength(100);
                entity.Property(m => m.FechaEnvio).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.HasOne(m => m.Remitente)
                    .WithMany()
                    .HasForeignKey(m => m.RemitenteId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(m => m.Destinatario)
                    .WithMany()
                    .HasForeignKey(m => m.DestinatarioId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ========== SEED DATA ==========

                  // Especies
                  modelBuilder.Entity<Especie>().HasData(
                  new Especie { Id = 1, Nombre = "Perro" },
                  new Especie { Id = 2, Nombre = "Gato" },
                  new Especie { Id = 3, Nombre = "Conejo" },
                  new Especie { Id = 4, Nombre = "Ave" },
                  new Especie { Id = 5, Nombre = "Reptil" },
                  new Especie { Id = 6, Nombre = "Roedor" },
                  new Especie { Id = 7, Nombre = "Otro" }
                  );

                  modelBuilder.Entity<TipoConsulta>().HasData(
                  new TipoConsulta { Id = 1, Nombre = "Consulta General" },
                  new TipoConsulta { Id = 2, Nombre = "Vacunación" },
                  new TipoConsulta { Id = 3, Nombre = "Desparasitación" },
                  new TipoConsulta { Id = 4, Nombre = "Cirugía" },
                  new TipoConsulta { Id = 5, Nombre = "Urgencia" },
                  new TipoConsulta { Id = 6, Nombre = "Control" },
                  new TipoConsulta { Id = 7, Nombre = "Estética" },
                  new TipoConsulta { Id = 8, Nombre = "Laboratorio" }
                  );
            }

            // Opcional: Configurar convenciones globales
            protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
            {
                  configurationBuilder.Properties<string>()
                  .HaveMaxLength(200); // Longitud máxima por defecto para strings

                  // configurationBuilder.Properties<DateTime>()
                  // .HaveColumnType("timestamp without time zone");
            }
      }