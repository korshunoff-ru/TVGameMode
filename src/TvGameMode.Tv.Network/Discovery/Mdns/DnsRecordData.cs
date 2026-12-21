using System.Net;

namespace TvGameMode.Tv.Network.Discovery.Mdns;

public sealed record DnsRecordData
{
    public static DnsRecordData Empty { get; } = new();

    public string? Target { get; init; }

    public IPAddress? Address { get; init; }

    public IReadOnlyDictionary<string, string> Text { get; init; } = new Dictionary<string, string>();
}
