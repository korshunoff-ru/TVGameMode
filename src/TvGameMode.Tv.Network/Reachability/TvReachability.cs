using TvGameMode.Core.Ports;
using TvGameMode.Core.Tv;

namespace TvGameMode.Tv.Network.Reachability;

public sealed class TvReachability(ITcpConnector connector, TimeProvider time) : ITvReachability
{
    private const int ProbeTimeoutMilliseconds = 1000;
    private const int PollIntervalMilliseconds = 500;

    private static readonly TimeSpan ProbeTimeout = TimeSpan.FromMilliseconds(ProbeTimeoutMilliseconds);
    private static readonly TimeSpan PollInterval = TimeSpan.FromMilliseconds(PollIntervalMilliseconds);

    public async Task<bool> IsReachableAsync(TvEndpoint endpoint, CancellationToken cancellationToken)
    {
        using var timeout = new CancellationTokenSource(ProbeTimeout, time);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeout.Token);
        try
        {
            return await connector.CanConnectAsync(endpoint, linked.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (timeout.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
        {
            return false;
        }
    }

    public async Task<bool> WaitUntilReachableAsync(TvEndpoint endpoint, TimeSpan timeout, CancellationToken cancellationToken)
    {
        var deadline = time.GetUtcNow() + timeout;
        while (true)
        {
            if (await IsReachableAsync(endpoint, cancellationToken).ConfigureAwait(false))
                return true;

            var remaining = deadline - time.GetUtcNow();
            if (remaining <= TimeSpan.Zero)
                return false;

            await Task.Delay(remaining < PollInterval ? remaining : PollInterval, time, cancellationToken).ConfigureAwait(false);
        }
    }
}
