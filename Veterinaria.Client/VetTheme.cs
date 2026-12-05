using MudBlazor;

namespace Veterinaria.Client;

/// <summary>
/// Tema compartido por el layout principal y el layout de autenticación.
/// </summary>
public static class VetTheme
{
    public static PaletteLight LightPalette { get; } = new()
    {
        Primary = "#6d28d9",
        Secondary = "#0891b2",
        Tertiary = "#059669",
        Background = "#f4f5fb",
        Surface = "#ffffff",
        AppbarBackground = "rgba(255,255,255,.82)",
        AppbarText = "#3f4457",
        DrawerBackground = "#fbfbfe",
        DrawerText = "#5b6178",
        DrawerIcon = "#8b90a4",
        TextPrimary = "#12141f",
        TextSecondary = "#5b6178",
        ActionDefault = "#8b90a4",
        GrayLight = "#eceef6",
        GrayLighter = "#f7f8fc",
        Info = "#0284c7",
        Success = "#059669",
        Warning = "#d97706",
        Error = "#e11d48",
        LinesDefault = "rgba(17,24,39,.10)",
        TableLines = "rgba(17,24,39,.08)",
        Divider = "rgba(17,24,39,.08)",
        OverlayLight = "rgba(17,24,39,.35)"
    };

    public static PaletteDark DarkPalette { get; } = new()
    {
        Primary = "#8b5cf6",
        Secondary = "#22d3ee",
        Tertiary = "#34d399",
        Background = "#07080f",
        Surface = "#0d0f1a",
        AppbarBackground = "rgba(9,10,20,.78)",
        AppbarText = "#c9cddd",
        DrawerBackground = "#080a13",
        DrawerText = "#949ab2",
        DrawerIcon = "#6c7288",
        TextPrimary = "#e9ebf5",
        TextSecondary = "#949ab2",
        TextDisabled = "rgba(233,235,245,.32)",
        ActionDefault = "#8e94ad",
        ActionDisabled = "rgba(233,235,245,.26)",
        GrayLight = "#1b1e30",
        GrayLighter = "#11131f",
        Info = "#38bdf8",
        Success = "#34d399",
        Warning = "#fbbf24",
        Error = "#fb7185",
        LinesDefault = "rgba(255,255,255,.075)",
        TableLines = "rgba(255,255,255,.06)",
        Divider = "rgba(255,255,255,.075)",
        OverlayLight = "rgba(3,4,10,.65)"
    };

    public static MudTheme Theme { get; } = new()
    {
        PaletteLight = LightPalette,
        PaletteDark = DarkPalette,
        LayoutProperties = new LayoutProperties
        {
            DefaultBorderRadius = "16px"
        }
    };
}
