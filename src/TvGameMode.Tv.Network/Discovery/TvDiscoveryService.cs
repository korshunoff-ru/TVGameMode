using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Tv;
using TvGameMode.Tv.Network.Arp;
using TvGameMode.Tv.Network.Discovery.Mdns;
using TvGameMode.Tv.Network.Discovery.Ssdp;

namespace TvGameMode.Tv.Network.Discovery;

public sealed class TvDiscoveryService(SsdpScanner ssdp, MdnsScanner mdns, ArpMacResolver arp) : ITvDiscovery
{
    public async Task<IReadOnlyList<DiscoveredTv>> DiscoverAsync(CancellationToken cancellationToken)
    {
        var scans = await Task.WhenAll(ssdp.ScanAsync(cancellationToken), mdns.ScanAsync(cancellationToken)).ConfigureAwait(false);
        return DiscoveredTvMerger.Merge(scans.SelectMany(found => found));
    }

    public async Task<DiscoveredTv?> FindAsync(TvIdentity identity, CancellationToken cancellationToken)
    {
        var discovered = await DiscoverAsync(cancellationToken).ConfigureAwait(false);
        var byUuid = discovered.FirstOrDefault(tv => TvUuid.AreSame(tv.Uuid, identity.Uuid));
        if (byUuid is not null || identity.Mac is not { } mac)
            return byUuid;

        return await FindByMacAsync(discovered, mac, cancellationToken).ConfigureAwait(false);
    }

    public Task<MacAddress?> ResolveMacAsync(IpAddressV4 ip, CancellationToken cancellationToken) =>
        arp.ResolveAsync(ip, cancellationToken);

    private async Task<DiscoveredTv?> FindByMacAsync(IReadOnlyList<DiscoveredTv> discovered, MacAddress mac, CancellationToken cancellationToken)
    {
        var macs = await Task.WhenAll(discovered.Select(tv => arp.ResolveAsync(tv.Ip, cancellationToken))).ConfigureAwait(false);
        var index = Array.FindIndex(macs, candidate => candidate == mac);
        return index < 0 ? null : discovered[index];
    }
}
