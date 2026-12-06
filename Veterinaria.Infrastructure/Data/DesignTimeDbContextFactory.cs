using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace Veterinaria.Infrastructure.Data;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var basePath = Path.GetFullPath(Path.Combine(
            Directory.GetCurrentDirectory(), 
            @"..\Veterinaria.API"));

        // En desarrollo la cadena vive en User Secrets (fuera del repositorio).
        var userSecretsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "Microsoft", "UserSecrets", "veterinaria-api-desarrollo", "secrets.json");

        // Permite migrar en servidores sin User Secrets:
        // ConnectionStrings__DefaultConnection="Host=...;Database=...;..."
        var envConnection = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
        var overrides = new Dictionary<string, string?>();
        if (!string.IsNullOrWhiteSpace(envConnection))
        {
            overrides["ConnectionStrings:DefaultConnection"] = envConnection;
        }

        var configuration = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"appsettings.Development.json", optional: true)
            .AddJsonFile(userSecretsPath, optional: true, reloadOnChange: false)
            .AddInMemoryCollection(overrides)
            .Build();

        // 3. Obtener la cadena de conexión por nombre
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        
        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException(
                "No se encontró la cadena de conexión 'DefaultConnection' en appsettings.json. " +
                $"Ruta buscada: {basePath}");
        }

        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        optionsBuilder.UseNpgsql(connectionString);

        return new ApplicationDbContext(optionsBuilder.Options);
    }
}