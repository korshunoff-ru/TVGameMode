using System.Globalization;
using TvGameMode.Core.Settings;

namespace TvGameMode.App.Localization;

public static class CultureResolver
{
    private const string FallbackLanguage = "en";

    public static CultureInfo Resolve(string setting, IReadOnlyCollection<string> available, CultureInfo system)
    {
        if (setting != Defaults.Language && FindAvailable(setting, available) is { } chosen)
            return chosen;

        return FindAvailable(system.Name, available) ?? CultureInfo.GetCultureInfo(FallbackLanguage);
    }

    private static CultureInfo? FindAvailable(string name, IReadOnlyCollection<string> available)
    {
        var culture = TryGetCulture(name);
        while (culture is { Name.Length: > 0 })
        {
            if (available.Contains(culture.Name, StringComparer.OrdinalIgnoreCase))
                return culture;

            culture = culture.Parent;
        }

        return null;
    }

    private static CultureInfo? TryGetCulture(string name)
    {
        try
        {
            return CultureInfo.GetCultureInfo(name, predefinedOnly: true);
        }
        catch (CultureNotFoundException)
        {
            return null;
        }
    }
}
