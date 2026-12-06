using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using MudBlazor.Services;
using System.Globalization;
using Veterinaria.Client;
using Veterinaria.Client.Components;
using Veterinaria.Client.Components.Pages;
using Veterinaria.Client.Interface;
using Veterinaria.Client.Service;

var builder = WebApplication.CreateBuilder(args);

var culture = new CultureInfo("es-DO");
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

if (builder.Environment.IsDevelopment())
{
    // Necesario para servir los assets de MudBlazor durante el desarrollo.
    builder.WebHost.UseStaticWebAssets();
}

// La API se consume desde el servidor Blazor, no desde el navegador.
// En desarrollo apunta a localhost; en producción, a la red interna de Docker.
var apiBaseUrl = builder.Configuration["ApiBaseUrl"];
if (string.IsNullOrWhiteSpace(apiBaseUrl))
{
    if (!builder.Environment.IsDevelopment())
    {
        throw new InvalidOperationException(
            "Falta la configuración ApiBaseUrl (por ejemplo, http://api:8080).");
    }

    apiBaseUrl = "https://localhost:5237";
}

builder.Services.AddScoped(_ =>
{
    var client = new HttpClient
    {
        BaseAddress = new Uri(apiBaseUrl)
    };
    client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
    return client;
});

// Las claves de Data Protection cifran las cookies y los circuitos de Blazor Server.
// En producción se guardan en un volumen para sobrevivir a reinicios y despliegues.
var keysPath = builder.Configuration["DataProtection:KeysPath"];
if (!string.IsNullOrWhiteSpace(keysPath))
{
    Directory.CreateDirectory(keysPath);
    builder.Services.AddDataProtection()
        .PersistKeysToFileSystem(new DirectoryInfo(keysPath))
        .SetApplicationName("VetCare");
}

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
    options.ForwardLimit = 2;
});

builder.Services.AddScoped<IMascotaServiceApi, MascotaService>();
builder.Services.AddScoped<IVeterinariaServiceApi, VeterinarioService>();
builder.Services.AddScoped<IConsultaServiceApi, ConsultaService>();
builder.Services.AddScoped<IAuthServiceApi, AuthService>();
builder.Services.AddScoped<INotificacionServiceApi, NotificacionService>();
builder.Services.AddScoped<IMensajeServiceApi, MensajeService>();
builder.Services.AddScoped<IHistorialMedicoServiceApi, HistorialMedicoService>();
builder.Services.AddScoped<ICitaServiceApi, CitaService>();
builder.Services.AddScoped<IMedicamentoServiceApi, MedicamentoService>();
builder.Services.AddScoped<IVacunaServiceApi, VacunaService>();
builder.Services.AddScoped<IPesoServiceApi, PesoService>();
builder.Services.AddScoped<IDashboardServiceApi, DashboardService>();
builder.Services.AddScoped<NotificationSignalRService>();

builder.Services.AddMudServices();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<AuthenticationStateProvider, JwtAuthenticationStateProvider>();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
var app = builder.Build();

app.UseForwardedHeaders();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Comprobación de salud para Docker y para el monitor de disponibilidad.
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();