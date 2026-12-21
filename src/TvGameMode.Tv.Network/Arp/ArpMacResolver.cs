using TvGameMode.Core.Domain;

namespace TvGameMode.Tv.Network.Arp;

public sealed class ArpMacResolver(IArpTable table, IHostPinger pinger)
{
    public async Task<MacAddress?> ResolveAsync(IpAddressV4 ip, CancellationToken cancellationToken)
    {
        if (table.Lookup(ip) is { } known)
            return known;

        if (!await pinger.IsAliveAsync(ip, cancellationToken).ConfigureAwait(false))
            return null;

        return table.Lookup(ip);
    }
}
