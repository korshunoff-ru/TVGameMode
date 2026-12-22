using Microsoft.Extensions.Hosting;
using TvGameMode.Core.Coordination;
using TvGameMode.Core.Switching;

namespace TvGameMode.App.Hosting;

public sealed class StreamEndService(StreamEndWatcher watcher, TimeProvider time) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeoutPolicy.StreamWatchInterval, time);
        while (await timer.WaitForNextTickAsync(stoppingToken).ConfigureAwait(false))
            await watcher.CheckAsync(stoppingToken).ConfigureAwait(false);
    }
}
