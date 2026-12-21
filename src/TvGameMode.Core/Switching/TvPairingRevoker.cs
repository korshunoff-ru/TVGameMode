using Microsoft.Extensions.Logging;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Switching;

public sealed class TvPairingRevoker(ISettingsStore store, ILogger<TvPairingRevoker> logger)
{
    public async Task RevokeIfRejectedAsync(StepResult result, SmartTvSettings tv, CancellationToken cancellationToken)
    {
        if (result.Failure?.Kind != FailureKind.PairingKeyInvalid || tv.Ip is not { } ip)
            return;

        var key = new PairingKey(tv.Platform, ip);
        await store.UpdateAsync(settings => settings with { Pairings = settings.Pairings.Remove(key) }, cancellationToken).ConfigureAwait(false);
        logger.LogError("TV {TvName} rejected the saved {Platform} credential, pairing was reset", tv.Name, tv.Platform);
    }
}
