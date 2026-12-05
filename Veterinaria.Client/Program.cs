using Microsoft.AspNetCore.Components.Authorization;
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

builder.WebHost.UseStaticWebAssets();
builder.WebHost.UseUrls("https://localhost:5000");

builder.Services.AddScoped<HttpClient>(sp =>
{
    var client = new HttpClient
    {
        BaseAddress = new Uri("https://localhost:5237")
    };
    client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
    return client;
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

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();