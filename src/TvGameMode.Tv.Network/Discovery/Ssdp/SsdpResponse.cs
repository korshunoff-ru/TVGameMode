using TvGameMode.Core.Domain;

namespace TvGameMode.Tv.Network.Discovery.Ssdp;

public sealed record SsdpResponse(IpAddressV4 Source, IReadOnlyDictionary<string, string> Headers)
{
    public string? Header(string name) => Headers.TryGetValue(name, out var value) ? value : null;
}
