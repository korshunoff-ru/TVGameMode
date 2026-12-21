using System.Collections.Immutable;
using Microsoft.Extensions.Logging;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Security;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Tv;

namespace TvGameMode.Tv.Network.Discovery;

public sealed class TvAddressRelocator(ITvDiscovery discovery, ISettingsStore store, ILogger<TvAddressRelocator> logger) : ITvAddressRelocator
{
    public async Task<bool> TryRelocateAsync(CancellationToken cancellationToken)
    {
        var tv = store.Current.SmartTv;
        if (tv.Ip is not { } oldIp || (tv.Uuid is null && tv.Mac is null))
            return false;

        var found = await discovery.FindAsync(new TvIdentity(tv.Uuid, tv.Mac), cancellationToken).ConfigureAwait(false);
        if (found is null || found.Ip == oldIp)
            return false;

        await store.UpdateAsync(settings => MoveTo(settings, oldIp, found), cancellationToken).ConfigureAwait(false);
        logger.LogWarning("TV {TvName} changed address from {OldIp} to {NewIp}", tv.Name, oldIp.Value, found.Ip.Value);
        return true;
    }

    private static AppSettings MoveTo(AppSettings settings, IpAddressV4 oldIp, DiscoveredTv found)
    {
        var tv = settings.SmartTv;
        return settings with
        {
            SmartTv = tv with { Ip = found.Ip, Uuid = tv.Uuid ?? found.Uuid },
            Pairings = MovePairing(settings, oldIp, found.Ip),
        };
    }

    private static ImmutableDictionary<PairingKey, Secret> MovePairing(AppSettings settings, IpAddressV4 oldIp, IpAddressV4 newIp)
    {
        var platform = settings.SmartTv.Platform;
        var oldKey = new PairingKey(platform, oldIp);
        return settings.Pairings.TryGetValue(oldKey, out var credential)
            ? settings.Pairings.Remove(oldKey).SetItem(new PairingKey(platform, newIp), credential)
            : settings.Pairings;
    }
}
