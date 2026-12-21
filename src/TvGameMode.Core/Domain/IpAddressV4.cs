using System.Net;
using System.Net.Sockets;

namespace TvGameMode.Core.Domain;

public readonly record struct IpAddressV4
{
    private const char OctetSeparator = '.';
    private const int OctetCount = 4;

    private IpAddressV4(string value) => Value = value;

    public string Value { get; }

    public static bool TryCreate(string? candidate, out IpAddressV4 address)
    {
        address = default;
        var text = candidate?.Trim();
        if (text is null || text.Split(OctetSeparator).Length != OctetCount)
            return false;

        if (!IPAddress.TryParse(text, out var parsed) || parsed.AddressFamily != AddressFamily.InterNetwork)
            return false;

        address = new IpAddressV4(parsed.ToString());
        return true;
    }
}
