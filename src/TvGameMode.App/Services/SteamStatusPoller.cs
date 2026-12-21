using Microsoft.Extensions.Hosting;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Steam;

namespace TvGameMode.App.Services;

public sealed class SteamStatusPoller(ISteamService steam, TimeProvider time) : BackgroundService
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(3);

    public event EventHandler<SteamState>? StateChanged;

    public SteamState State { get; private set; } = SteamState.NotRunning;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(PollInterval, time);
        do
        {
            await PollAsync(stoppingToken).ConfigureAwait(false);
        }
        while (await timer.WaitForNextTickAsync(stoppingToken).ConfigureAwait(false));
    }

    private async Task PollAsync(CancellationToken cancellationToken)
    {
        var state = await steam.GetStateAsync(cancellationToken).ConfigureAwait(false);
        if (state == State)
            return;

        State = state;
        StateChanged?.Invoke(this, state);
    }
}
