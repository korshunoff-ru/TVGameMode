using TvGameMode.Core.Tv;

namespace TvGameMode.Core.Ports;

public interface ITvReachability
{
    Task<bool> IsReachableAsync(TvEndpoint endpoint, CancellationToken cancellationToken);

    Task<bool> WaitUntilReachableAsync(TvEndpoint endpoint, TimeSpan timeout, CancellationToken cancellationToken);
}
