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

// 2. Configuración de CORS (hacerlo primero)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorClient",
        policy =>
        {
            // Añade los puertos donde corre tu cliente Blazor
            policy.WithOrigins("https://localhost:5001", "https://localhost:5000", "https://localhost:5126")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials(); // Importante si usas autenticación
        });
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
app.UseHttpsRedirection();
app.UseCors("AllowBlazorClient"); // Asegúrate que esté antes de UseAuthorization
app.UseAuthentication();
app.UseAuthorization();

// 3. Mapeo de endpoints
app.MapControllers();
app.MapHub<NotificationHub>("/hubs/notificaciones");

// 4. Endpoint de ejemplo (puedes eliminarlo después)
app.MapGet("/api/test", () => "API funcionando correctamente");

app.Run();