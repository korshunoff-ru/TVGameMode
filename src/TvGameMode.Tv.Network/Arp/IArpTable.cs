using TvGameMode.Core.Domain;

namespace TvGameMode.Tv.Network.Arp;

public interface IArpTable
{
    MacAddress? Lookup(IpAddressV4 ip);
}
