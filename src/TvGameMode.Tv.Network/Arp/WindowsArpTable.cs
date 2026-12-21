using System.Net;
using System.Runtime.Versioning;
using TvGameMode.Core.Domain;
using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.Networking.WinSock;
using Windows.Win32.NetworkManagement.IpHelper;

namespace TvGameMode.Tv.Network.Arp;

[SupportedOSPlatform("windows6.0.6000")]
public sealed class WindowsArpTable : IArpTable
{
    private const int MacLength = 6;

    public unsafe MacAddress? Lookup(IpAddressV4 ip)
    {
        MIB_IPNET_TABLE2* table;
        if (PInvoke.GetIpNetTable2(ADDRESS_FAMILY.AF_INET, &table) != WIN32_ERROR.NO_ERROR)
            return null;

        try
        {
            return FindMac(table, ip);
        }
        finally
        {
            PInvoke.FreeMibTable(table);
        }
    }

    private static unsafe MacAddress? FindMac(MIB_IPNET_TABLE2* table, IpAddressV4 ip)
    {
        var wanted = BitConverter.ToUInt32(IPAddress.Parse(ip.Value).GetAddressBytes());
        foreach (var row in table->Table.AsSpan((int)table->NumEntries))
        {
            if (row.Address.Ipv4.sin_addr.S_un.S_addr == wanted && IsResolved(row))
                return ToMac(row);
        }

        return null;
    }

    private static bool IsResolved(MIB_IPNET_ROW2 row) =>
        row.PhysicalAddressLength == MacLength
        && row.State is not (NL_NEIGHBOR_STATE.NlnsUnreachable or NL_NEIGHBOR_STATE.NlnsIncomplete);

    private static MacAddress? ToMac(MIB_IPNET_ROW2 row)
    {
        var text = string.Join(':', row.PhysicalAddress.AsReadOnlySpan()[..MacLength].ToArray().Select(octet => octet.ToString("X2", System.Globalization.CultureInfo.InvariantCulture)));
        return MacAddress.TryCreate(text, out var mac) ? mac : null;
    }
}
