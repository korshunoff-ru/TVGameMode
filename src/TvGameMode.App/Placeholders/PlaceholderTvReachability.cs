using TvGameMode.Core.Ports;
using TvGameMode.Core.Tv;

namespace TvGameMode.App.Placeholders;

public sealed class PlaceholderTvReachability : ITvReachability
{
    public Task<bool> IsReachableAsync(TvEndpoint endpoint, CancellationToken cancellationToken) => Task.FromResult(true);

    public Task<bool> WaitUntilReachableAsync(TvEndpoint endpoint, TimeSpan timeout, CancellationToken cancellationToken) =>
        Task.FromResult(true);
}
