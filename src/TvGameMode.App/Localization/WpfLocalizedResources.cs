using System.Collections;
using System.Globalization;
using System.Resources;
using System.Windows;

namespace TvGameMode.App.Localization;

public sealed class WpfLocalizedResources : ILocalizedResources
{
    public const string KeyPrefix = "Str_";

    private const string ResourceBaseName = "TvGameMode.App.Resources.Strings";

    private readonly ResourceManager _manager = new(ResourceBaseName, typeof(WpfLocalizedResources).Assembly);

    public void Reload()
    {
        var culture = UiLanguage.Culture;
        foreach (var key in KeysOfNeutralLanguage())
            Application.Current.Resources[KeyPrefix + key] = _manager.GetString(key, culture);
    }

    private IEnumerable<string> KeysOfNeutralLanguage() =>
        _manager.GetResourceSet(CultureInfo.InvariantCulture, createIfNotExists: true, tryParents: true)!
            .Cast<DictionaryEntry>()
            .Select(entry => (string)entry.Key);
}
