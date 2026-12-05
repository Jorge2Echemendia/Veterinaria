namespace Veterinaria.Client.Service;

/// <summary>
/// Punto único donde se decide a qué panel entra cada rol tras autenticarse.
/// </summary>
public static class PanelRoute
{
    public const string Cliente = "/dashboard";
    public const string Veterinario = "/dashboard-vet";
    public const string Administrador = "/veterinarios";

    public static string ParaRol(string? rol) => rol switch
    {
        "Veterinario" => Veterinario,
        "Administrador" => Administrador,
        _ => Cliente
    };
}
