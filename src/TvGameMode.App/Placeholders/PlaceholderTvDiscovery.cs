using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Tv;

namespace TvGameMode.App.Placeholders;

public sealed class PlaceholderTvDiscovery : ITvDiscovery
{
    private const string DemoMac = "A4:7E:39:1B:C2:08";

    public Task<IReadOnlyList<DiscoveredTv>> DiscoverAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<DiscoveredTv>>(DemoTelevisions.All);

    public Task<DiscoveredTv?> FindAsync(TvIdentity identity, CancellationToken cancellationToken) =>
        Task.FromResult<DiscoveredTv?>(null);

    public Task<MacAddress?> ResolveMacAsync(IpAddressV4 ip, CancellationToken cancellationToken) =>
        Task.FromResult(MacAddress.TryCreate(DemoMac, out var mac) ? mac : (MacAddress?)null);
}
