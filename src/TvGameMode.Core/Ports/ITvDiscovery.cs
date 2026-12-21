using TvGameMode.Core.Domain;
using TvGameMode.Core.Tv;

namespace TvGameMode.Core.Ports;

public interface ITvDiscovery
{
    Task<IReadOnlyList<DiscoveredTv>> DiscoverAsync(CancellationToken cancellationToken);

    Task<DiscoveredTv?> FindAsync(TvIdentity identity, CancellationToken cancellationToken);

    Task<MacAddress?> ResolveMacAsync(IpAddressV4 ip, CancellationToken cancellationToken);
}
