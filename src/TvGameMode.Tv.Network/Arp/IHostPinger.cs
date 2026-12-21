using TvGameMode.Core.Domain;

namespace TvGameMode.Tv.Network.Arp;

public interface IHostPinger
{
    Task<bool> IsAliveAsync(IpAddressV4 ip, CancellationToken cancellationToken);
}
