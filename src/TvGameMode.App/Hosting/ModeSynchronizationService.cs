using Microsoft.Extensions.Hosting;
using TvGameMode.Core.Coordination;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Modes;
using TvGameMode.Core.Ports;

namespace TvGameMode.App.Hosting;

public sealed class ModeSynchronizationService(
    ModeWatcher watcher,
    ModeCoordinator coordinator,
    IDisplayService displays,
    ISettingsAccessor settings) : IHostedService
{
    public Task StartAsync(CancellationToken cancellationToken)
    {
        coordinator.ApplyDetectedMode(ModeDetector.Detect(settings.Current, displays.GetState()));
        watcher.ModeDetected += OnModeDetected;
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        watcher.ModeDetected -= OnModeDetected;
        return Task.CompletedTask;
    }

    private void OnModeDetected(object? sender, Mode? mode) => coordinator.ApplyDetectedMode(mode);
}
