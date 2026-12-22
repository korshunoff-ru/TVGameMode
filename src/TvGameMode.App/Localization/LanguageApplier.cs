using System.Globalization;
using TvGameMode.Core.Settings;

namespace TvGameMode.App.Localization;

public sealed class LanguageApplier(LanguageCatalog catalog)
{
    private readonly CultureInfo _system = CultureInfo.CurrentUICulture;

    public void Apply(string setting)
    {
        var culture = CultureResolver.Resolve(setting, catalog.Codes, _system);
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        CultureInfo.CurrentUICulture = culture;
        if (setting == Defaults.Language)
            return;

        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.CurrentCulture = culture;
    }
}
