using System.Globalization;

namespace TvGameMode.App.Localization;

public sealed class LanguageApplier(IUiCulture uiCulture, ILocalizedResources resources)
{
    public void Apply(CultureInfo culture)
    {
        uiCulture.Use(culture);
        resources.Reload();
    }
}
