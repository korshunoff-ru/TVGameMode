using System.Net;
using TvGameMode.Core.Domain;

namespace TvGameMode.Tv.Network.Wol;

public sealed class WakeOnLanTargets(IBroadcastAddressSource broadcasts)
{
    public const int WakeOnLanPort = 9;

    public IReadOnlyList<IPEndPoint> For(IpAddressV4 tvIp)
    {
        List<IPEndPoint> targets = [new IPEndPoint(IPAddress.Broadcast, WakeOnLanPort)];
        if (broadcasts.FindFor(tvIp) is { } subnetBroadcast && !subnetBroadcast.Equals(IPAddress.Broadcast))
            targets.Add(new IPEndPoint(subnetBroadcast, WakeOnLanPort));

        return targets;
    }
}
