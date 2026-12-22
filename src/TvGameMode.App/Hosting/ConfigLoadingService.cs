using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TvGameMode.App.Localization;
using TvGameMode.Core.Config;
using TvGameMode.Core.Coordination;

namespace TvGameMode.App.Hosting;

public sealed class ConfigLoadingService(
    PersistentSettingsStore store,
    ModeCoordinator coordinator,
    LanguageApplier language,
    ILogger<ConfigLoadingService> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await store.LoadAsync(cancellationToken).ConfigureAwait(false);
        language.Apply(store.Current.App.Language);
        coordinator.RefreshConfiguration();
        logger.LogInformation("TV Game Mode started, configuration load outcome: {Outcome}", store.LastLoad?.Outcome);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
