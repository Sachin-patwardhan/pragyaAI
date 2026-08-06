using MudBlazor;

namespace PragyaAI.Web.Themes;

public static class PragyaTheme
{
    public static readonly MudTheme Default = new()
    {
        PaletteLight = new PaletteLight
        {
            Primary = BrandColors.Primary,
            Secondary = BrandColors.Secondary,

            Background = BrandColors.Background,
            Surface = BrandColors.Surface,

            AppbarBackground = BrandColors.Primary,
            DrawerBackground = BrandColors.Primary,

            DrawerText = BrandColors.DrawerText,
            DrawerIcon = BrandColors.DrawerIcon,

            Success = BrandColors.Success,
            Warning = BrandColors.Warning,
            Error = BrandColors.Error,
            Info = BrandColors.Info,

            TextPrimary = BrandColors.TextPrimary,
            TextSecondary = BrandColors.TextSecondary
        },

        Typography = new Typography
        {
            Default = new DefaultTypography
            {
                FontFamily = new[]
                {
                    "Inter",
                    "Segoe UI",
                    "Roboto",
                    "Arial",
                    "sans-serif"
                }
            }
        },

        LayoutProperties = new LayoutProperties
        {
            DefaultBorderRadius = "8px"
        }
    };
}