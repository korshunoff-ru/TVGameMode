using TvGameMode.Core.Domain;
using TvGameMode.Tv.Network.Arp;

namespace TvGameMode.Tv.Tests.Support;

public sealed class FakeArpTable : IArpTable
{
    public Dictionary<string, MacAddress> Entries { get; } = [];

    public MacAddress? Lookup(IpAddressV4 ip) => Entries.TryGetValue(ip.Value, out var mac) ? mac : null;
}
