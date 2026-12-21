using System.Net;
using TvGameMode.Core.Domain;
using TvGameMode.Tv.Network.Wol;

namespace TvGameMode.Tv.Tests.Support;

public sealed class FakeBroadcastAddressSource(IPAddress? subnetBroadcast) : IBroadcastAddressSource
{
    public IPAddress? FindFor(IpAddressV4 host) => subnetBroadcast;
}
