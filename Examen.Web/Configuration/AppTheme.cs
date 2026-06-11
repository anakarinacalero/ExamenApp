using MudBlazor;

namespace Examen.Web.Configuration;

public static class AppTheme
{
    public static MudTheme Theme { get; } = new()
    {
        PaletteLight = new PaletteLight()
        {
            Primary               = "#9A7800",
            PrimaryContrastText   = "#FFFFFF",
            Secondary             = "#6B6560",
            SecondaryContrastText = "#FFFFFF",
            Tertiary              = "#2A7A55",
            TertiaryContrastText  = "#FFFFFF",
            Background            = "#FFFFFF",
            BackgroundGray        = "#F8F7F4",
            Surface               = "#FFFFFF",
            DrawerBackground      = "#EEEBE5",
            AppbarBackground      = "#FFFFFF",
            AppbarText            = "#1A1816",
            TextPrimary           = "#1A1816",
            TextSecondary         = "#6B6560",
            TextDisabled          = "#A8A39C",
            ActionDefault         = "#A8A39C",
            Divider               = "#E0DDD6",
            DividerLight          = "#EAE7E0",
            TableLines            = "#E0DDD6",
            TableStriped          = "#F8F7F4",
            TableHover            = "rgba(154,120,0,0.08)",
            LinesDefault          = "#E0DDD6",
            LinesInputs           = "#E0DDD6",
            Success               = "#2A7A55",
            SuccessContrastText   = "#FFFFFF",
            Error                 = "#BF3A3A",
            ErrorContrastText     = "#FFFFFF",
            Warning               = "#E8C547",
            WarningContrastText   = "#1A1816",
            Info                  = "#9A7800",
            InfoContrastText      = "#FFFFFF",
            Dark                  = "#1A1816",
            DarkContrastText      = "#FFFFFF",
        }
    };
}
