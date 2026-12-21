namespace TvGameMode.Core.Coordination;

public sealed class SetupWarningThrottle(TimeProvider time)
{
    private static readonly TimeSpan MinInterval = TimeSpan.FromSeconds(5);

    private long? _lastTimestamp;

    public bool TryAcquire()
    {
        var now = time.GetTimestamp();
        if (_lastTimestamp is { } last && time.GetElapsedTime(last, now) < MinInterval)
            return false;

        _lastTimestamp = now;
        return true;
    }
}
