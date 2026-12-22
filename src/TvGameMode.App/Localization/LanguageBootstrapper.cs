using TvGameMode.Core.Ports;

namespace TvGameMode.App.Localization;

public sealed class LanguageBootstrapper(LanguageResolver resolver, LanguageApplier applier, IObservableSettingsStore store)
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var setting = store.Current.App.Language;
        var culture = resolver.Resolve(setting);
        applier.Apply(culture);
        if (setting == culture.Name)
            return;

        await store.UpdateAsync(settings => settings with { App = settings.App with { Language = culture.Name } }, cancellationToken);
    }
}
