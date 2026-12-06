using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Veterinaria.Application.Interface;
using Veterinaria.Application.Mapping;
using Veterinaria.Application.Services;
using Veterinaria.Domain.Repositories;
using Veterinaria.Infrastructure.Data;
using Veterinaria.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpOverrides;
using Veterinaria.Domain.Interface;
using Veterinaria.Infrastructure.Security;
using Veterinaria.Application.Interfaces;
using Veterinaria.API.Hubs;
using Veterinaria.API.Security;
using Veterinaria.API.Services;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

var jwtSettings = builder.Configuration.GetSection("Jwt");
var jwtKey = jwtSettings["Key"];
if (string.IsNullOrWhiteSpace(jwtKey) || jwtKey.Length < 32)
{
    throw new InvalidOperationException(
        "Falta Jwt:Key o tiene menos de 32 caracteres. En desarrollo ejecuta: " +
        "dotnet user-secrets set \"Jwt:Key\" \"<clave-de-al-menos-32-caracteres>\" --project Veterinaria.Api");
}

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Falta ConnectionStrings:DefaultConnection. En desarrollo ejecuta: " +
        "dotnet user-secrets set \"ConnectionStrings:DefaultConnection\" \"<cadena-de-conexion>\" --project Veterinaria.Api");
}

var key = Encoding.UTF8.GetBytes(jwtKey);

// 1. Configuración de Logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// 2. Configuración de CORS
// En producción el navegador no llama a la API directamente: el cliente Blazor
// (servidor) consume la API por la red interna de Docker. Aun así, los orígenes
// se leen de configuración para poder ajustarlos sin recompilar.
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();
if (allowedOrigins is null || allowedOrigins.Length == 0)
{
    allowedOrigins = new[]
    {
        "https://localhost:5001",
        "https://localhost:5000",
        "https://localhost:5126"
    };
}

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorClient",
        policy => policy.WithOrigins(allowedOrigins)
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials());
});

// 2.1. Forwarded headers: la API está detrás de un proxy (Caddy) delante del cliente.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
    options.ForwardLimit = 2;
});

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key),
    };

    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];
            var path = context.HttpContext.Request.Path;
            if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
            {
                context.Token = accessToken;
            }
            return Task.CompletedTask;
        }
    };
});

// 3. Registro de DbContext con PostgreSQL
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

// 4. Registro de Repositorios
builder.Services.AddScoped<IMascotaInterface, MascotaRepository>();
builder.Services.AddScoped<IConsultaInterface, ConsultaRepository>();
builder.Services.AddScoped<IUsersInterface, UserRepository>();
builder.Services.AddScoped<IVeterinarioInterface, VeterinariaRepository>();
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<INotificacionInterface, NotificacionRepository>();
builder.Services.AddScoped<IMensajeInterface, MensajeRepository>();
builder.Services.AddScoped<IHistorialMedicoInterface, HistorialMedicoRepository>();
builder.Services.AddScoped<ICitaInterface, CitaRepository>();
builder.Services.AddScoped<IMedicamentoInterface, MedicamentoRepository>();
builder.Services.AddScoped<IVacunaInterface, VacunaRepository>();
builder.Services.AddScoped<IPesoHistorialInterface, PesoHistorialRepository>();

// 5. Registro de Servicios de Aplicación
builder.Services.AddScoped<IMascotaService, MascotaService>();
builder.Services.AddScoped<IConsultaService, ConsultaService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IVeterinariaService, VeterinariaService>();
builder.Services.AddScoped<INotificacionService, NotificacionService>();
builder.Services.AddScoped<IMensajeService, MensajeService>();
builder.Services.AddScoped<IHistorialMedicoService, HistorialMedicoService>();
builder.Services.AddScoped<ICitaService, CitaService>();
builder.Services.AddScoped<IMedicamentoService, MedicamentoService>();
builder.Services.AddScoped<IVacunaService, VacunaService>();
builder.Services.AddScoped<IPesoHistorialService, PesoHistorialService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<ImageKitService>();
builder.Services.AddScoped<PdfExportService>();

// 6. Configuración de AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<CurrentUserAccess>();

builder.Services.AddSignalR();

// 7. Configuración de Controladores
builder.Services.AddControllers();
builder.Services.AddAuthorization();

// 8. Configuración de Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Veterinaria API",
        Version = "v1",
        Description = "API para el sistema de gestión veterinaria"
    });
});

var app = builder.Build();

// Configuración del Pipeline HTTP

// 0. Respetar el esquema/host originales cuando hay un proxy delante.
app.UseForwardedHeaders();

// 1. Swagger solo en desarrollo
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Veterinaria API v1");
        c.RoutePrefix = "swagger"; // Accede en /swagger
    });
}

// 2. Middlewares esenciales
// Sin UseHttpsRedirection: en producción el TLS lo termina Caddy y el tráfico
// interno entre contenedores viaja por HTTP.
app.UseCors("AllowBlazorClient"); // Asegúrate que esté antes de UseAuthorization
app.UseAuthentication();
app.UseAuthorization();

// 3. Mapeo de endpoints
app.MapControllers();
app.MapHub<NotificationHub>("/hubs/notificaciones");

// 4. Endpoints de salud.
// /health solo comprueba que el proceso responde (lo usa Docker).
// /ready además verifica la conexión con PostgreSQL.
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapGet("/ready", async (ApplicationDbContext db, CancellationToken cancellationToken) =>
{
    using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
    timeout.CancelAfter(TimeSpan.FromSeconds(5));

    try
    {
        var canConnect = await db.Database.CanConnectAsync(timeout.Token);
        return canConnect
            ? Results.Ok(new { status = "ready", database = "up" })
            : Results.Json(
                new { status = "not-ready", database = "down" },
                statusCode: StatusCodes.Status503ServiceUnavailable);
    }
    catch
    {
        return Results.Json(
            new { status = "not-ready", database = "down" },
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }
});

// 5. Endpoint de ejemplo (puedes eliminarlo después)
app.MapGet("/api/test", () => "API funcionando correctamente");

app.Run();