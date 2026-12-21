using System.Net;
using TvGameMode.Core.Domain;

namespace TvGameMode.Tv.Network.Wol;

public interface IBroadcastAddressSource
{
    IPAddress? FindFor(IpAddressV4 host);
}
