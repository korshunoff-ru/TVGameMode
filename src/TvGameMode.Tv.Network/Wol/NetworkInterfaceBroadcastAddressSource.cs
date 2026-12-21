using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using TvGameMode.Core.Domain;

namespace TvGameMode.Tv.Network.Wol;

public sealed class NetworkInterfaceBroadcastAddressSource : IBroadcastAddressSource
{
    public IPAddress? FindFor(IpAddressV4 host)
    {
        var hostAddress = IPAddress.Parse(host.Value);
        return LocalIpv4Addresses()
            .Select(unicast => SubnetMath.BroadcastIfSameSubnet(unicast.Address, unicast.IPv4Mask, hostAddress))
            .FirstOrDefault(broadcast => broadcast is not null);
    }

    private static IEnumerable<UnicastIPAddressInformation> LocalIpv4Addresses() =>
        NetworkInterface.GetAllNetworkInterfaces()
            .Where(adapter => adapter.OperationalStatus == OperationalStatus.Up)
            .SelectMany(UnicastAddressesOf)
            .Where(unicast => unicast.Address.AddressFamily == AddressFamily.InterNetwork && unicast.IPv4Mask is not null);

    private static UnicastIPAddressInformationCollection UnicastAddressesOf(NetworkInterface adapter) =>
        adapter.GetIPProperties().UnicastAddresses;
}
