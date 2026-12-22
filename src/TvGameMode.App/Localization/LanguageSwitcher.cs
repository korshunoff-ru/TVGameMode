using TvGameMode.App.Services;
using TvGameMode.Core.Ports;

namespace TvGameMode.App.Localization;

public sealed class LanguageSwitcher(
    LanguageResolver resolver,
    LanguageApplier applier,
    IObservableSettingsStore store,
    IEnumerable<ILanguageAware> languageAware,
    IBindingRefresher bindings,
    DeviceCatalog devices)
{
    public async Task SwitchAsync(string language, CancellationToken cancellationToken)
    {
        var culture = resolver.Resolve(language);
        applier.Apply(culture);
        await store.UpdateAsync(settings => settings with { App = settings.App with { Language = culture.Name } }, cancellationToken);
        foreach (var item in languageAware)
            item.OnLanguageChanged();

        bindings.RefreshAll();
        await devices.RefreshQuietlyAsync(cancellationToken);
        bindings.RefreshAll();
    }
}
