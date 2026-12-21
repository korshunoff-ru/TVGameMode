using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Tv;

namespace TvGameMode.Core.Tests.Support.Fakes;

public sealed class FakeTvReachability(CallLog? log = null) : ITvReachability
{
    public bool IsReachable { get; set; } = true;

    public IReadOnlyList<IpAddressV4>? ReachableAddresses { get; set; }

    public bool BecomesReachableWhileWaiting { get; set; }

    public List<TvEndpoint> Probed { get; } = [];

    public List<TimeSpan> Waited { get; } = [];

    public Task<bool> IsReachableAsync(TvEndpoint endpoint, CancellationToken cancellationToken)
    {
        log?.Record("tv.probe");
        Probed.Add(endpoint);
        return Task.FromResult(ReachableAddresses?.Contains(endpoint.Ip) ?? IsReachable);
    }

    public Task<bool> WaitUntilReachableAsync(TvEndpoint endpoint, TimeSpan timeout, CancellationToken cancellationToken)
    {
        log?.Record("tv.wait");
        Waited.Add(timeout);
        return Task.FromResult(BecomesReachableWhileWaiting);
    }
}
