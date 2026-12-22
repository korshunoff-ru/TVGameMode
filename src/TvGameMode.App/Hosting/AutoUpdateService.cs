using Microsoft.Extensions.Hosting;
using TvGameMode.Core.Coordination;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Updates;

namespace TvGameMode.App.Hosting;

public sealed class AutoUpdateService(UpdateService updates, ISettingsAccessor settings, ModeCoordinator coordinator, TimeProvider time) : BackgroundService
{
    private static readonly TimeSpan CheckInterval = TimeSpan.FromDays(1);
    private static readonly TimeSpan SwitchRetryInterval = TimeSpan.FromMinutes(1);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (updates.IsSupported)
        {
            await WaitForSwitchAsync(stoppingToken);
            await (settings.Current.App.AutoUpdate ? updates.CheckAsync(stoppingToken) : updates.FindAsync(stoppingToken));
            await Task.Delay(CheckInterval, time, stoppingToken);
        }
    }

    private async Task WaitForSwitchAsync(CancellationToken cancellationToken)
    {
        while (coordinator.State.IsSwitching)
            await Task.Delay(SwitchRetryInterval, time, cancellationToken);
    }
}
