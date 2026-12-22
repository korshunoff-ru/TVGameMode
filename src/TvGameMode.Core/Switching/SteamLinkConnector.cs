using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Core.Steam;

namespace TvGameMode.Core.Switching;

public sealed class SteamLinkConnector(ISteamStreamProbe probe, TvCommandRunner runner, TimeProvider time)
{
    public Task<StreamSnapshot?> ReadBaselineAsync(CancellationToken cancellationToken) => probe.ReadAsync(cancellationToken);

    public async Task<StepResult> ConnectAsync(ITvSteamLink steamLink, StreamSnapshot? baseline, CancellationToken cancellationToken)
    {
        if (baseline is null)
            return await PressConnectAsync(steamLink, cancellationToken).ConfigureAwait(false);

        for (var attempt = 1; attempt <= TimeoutPolicy.SteamLinkConfirmAttempts; attempt++)
        {
            if (await HasStartedAsync(baseline, cancellationToken).ConfigureAwait(false))
                return StepResult.Success;

            await PressConnectAsync(steamLink, cancellationToken).ConfigureAwait(false);
            if (await WaitForStreamAsync(baseline, cancellationToken).ConfigureAwait(false))
                return StepResult.Success;
        }

        return StepResult.Failed(new StepFailure(FailureKind.SteamLinkNotConnected));
    }

    private Task<StepResult> PressConnectAsync(ITvSteamLink steamLink, CancellationToken cancellationToken) =>
        runner.RunAsync(steamLink.ConnectAsync, TimeoutPolicy.SteamLinkAttempts, cancellationToken);

    private async Task<bool> WaitForStreamAsync(StreamSnapshot baseline, CancellationToken cancellationToken)
    {
        var started = time.GetTimestamp();
        while (time.GetElapsedTime(started) < TimeoutPolicy.SteamLinkConfirmWait)
        {
            if (await HasStartedAsync(baseline, cancellationToken).ConfigureAwait(false))
                return true;

            await Task.Delay(TimeoutPolicy.StreamPollInterval, time, cancellationToken).ConfigureAwait(false);
        }

        return false;
    }

    private async Task<bool> HasStartedAsync(StreamSnapshot baseline, CancellationToken cancellationToken) =>
        await probe.ReadAsync(cancellationToken).ConfigureAwait(false) is { IsStreaming: true } current
        && current.SessionId != baseline.SessionId;
}
