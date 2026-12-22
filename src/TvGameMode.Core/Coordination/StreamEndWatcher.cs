using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Switching;

namespace TvGameMode.Core.Coordination;

public sealed class StreamEndWatcher(ModeCoordinator coordinator, ISettingsStore settings, ISteamStreamProbe probe, TimeProvider time)
{
    private bool _hasSeenStream;
    private DateTimeOffset? _endedAt;

    private bool IsWatching =>
        coordinator.State is { IsSwitching: false, ActiveMode: Mode.Tv } && settings.Current.SmartTv.IsStreaming;

    public async Task CheckAsync(CancellationToken cancellationToken)
    {
        if (!IsWatching)
        {
            Reset();
            return;
        }

        if (await probe.ReadAsync(cancellationToken).ConfigureAwait(false) is not { } snapshot || !HasEnded(snapshot.IsStreaming))
            return;

        Reset();
        await coordinator.SwitchAsync(Mode.Pc, cancellationToken).ConfigureAwait(false);
    }

    private bool HasEnded(bool isStreaming)
    {
        _hasSeenStream |= isStreaming;
        if (isStreaming || !_hasSeenStream)
        {
            _endedAt = null;
            return false;
        }

        _endedAt ??= time.GetUtcNow();
        return time.GetUtcNow() - _endedAt >= TimeoutPolicy.StreamEndGrace;
    }

    private void Reset()
    {
        _hasSeenStream = false;
        _endedAt = null;
    }
}
