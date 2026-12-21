using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Tv;

namespace TvGameMode.Core.Tests.Support.Fakes;

public sealed class FakeTvDiscovery : ITvDiscovery
{
    public IReadOnlyList<DiscoveredTv> Discovered { get; set; } = [];

    public DiscoveredTv? FoundTv { get; set; }

    public MacAddress? ResolvedMac { get; set; }

    public Task<IReadOnlyList<DiscoveredTv>> DiscoverAsync(CancellationToken cancellationToken) => Task.FromResult(Discovered);

    public Task<DiscoveredTv?> FindAsync(TvIdentity identity, CancellationToken cancellationToken) => Task.FromResult(FoundTv);

    public Task<MacAddress?> ResolveMacAsync(IpAddressV4 ip, CancellationToken cancellationToken) => Task.FromResult(ResolvedMac);
}
