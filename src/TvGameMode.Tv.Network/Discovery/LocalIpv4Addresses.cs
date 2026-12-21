using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace TvGameMode.Tv.Network.Discovery;

internal static class LocalIpv4Addresses
{
    public static IReadOnlyList<IPAddress> List() =>
    [
        .. NetworkInterface.GetAllNetworkInterfaces()
            .Where(IsUsable)
            .SelectMany(adapter => adapter.GetIPProperties().UnicastAddresses)
            .Select(unicast => unicast.Address)
            .Where(address => address.AddressFamily == AddressFamily.InterNetwork),
    ];

    private static bool IsUsable(NetworkInterface adapter) =>
        adapter.OperationalStatus == OperationalStatus.Up
        && adapter.NetworkInterfaceType != NetworkInterfaceType.Loopback
        && adapter.SupportsMulticast;
}
