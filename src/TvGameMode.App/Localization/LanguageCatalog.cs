using System.Globalization;
using System.Resources;

namespace TvGameMode.App.Localization;

public sealed class LanguageCatalog
{
    private const string ResourceBaseName = "TvGameMode.App.Resources.Strings";

    private readonly Lazy<IReadOnlyList<LanguageOption>> _options = new(Discover);

    public IReadOnlyList<LanguageOption> Options => _options.Value;

    public IReadOnlyCollection<string> Codes => [.. Options.Select(option => option.Code)];

    private static IReadOnlyList<LanguageOption> Discover()
    {
        var manager = new ResourceManager(ResourceBaseName, typeof(LanguageCatalog).Assembly);
        return
        [
            .. CultureInfo.GetCultures(CultureTypes.NeutralCultures)
                .Where(culture => culture.Name.Length > 0 && HasTranslation(manager, culture))
                .Select(ToOption)
                .OrderBy(option => option.Name, StringComparer.CurrentCultureIgnoreCase),
        ];
    }

    private static bool HasTranslation(ResourceManager manager, CultureInfo culture) =>
        manager.GetResourceSet(culture, createIfNotExists: true, tryParents: false) is not null;

    private static LanguageOption ToOption(CultureInfo culture) =>
        new(culture.Name, culture.TextInfo.ToUpper(culture.NativeName[0]) + culture.NativeName[1..]);
}
