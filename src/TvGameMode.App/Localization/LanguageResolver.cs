using System.Globalization;

namespace TvGameMode.App.Localization;

public sealed class LanguageResolver(LanguageCatalog catalog)
{
    private readonly CultureInfo _system = CultureInfo.CurrentUICulture;

    public CultureInfo Resolve(string setting) => CultureResolver.Resolve(setting, catalog.Codes, _system);
}
