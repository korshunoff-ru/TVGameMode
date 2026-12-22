using System.Globalization;

namespace TvGameMode.App.Localization;

public sealed class ProcessUiCulture : IUiCulture
{
    public void Use(CultureInfo culture)
    {
        UiLanguage.Culture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;
        CultureInfo.CurrentCulture = culture;
    }
}
