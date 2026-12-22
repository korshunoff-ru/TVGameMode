using System.Net.Sockets;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Tv;

namespace TvGameMode.Tv.Network.Discovery.Mdns;

public static class MdnsServiceInterpreter
{
    public static readonly IReadOnlyList<string> ServiceNames = ["_androidtvremote2._tcp.local", "_googlecast._tcp.local"];

    private const string FriendlyNameKey = "fn";
    private const string ModelKey = "md";
    private const string UuidKey = "id";
    private const string InstanceSeparator = "._";

    public static DiscoveredTv? Interpret(Datagram datagram)
    {
        if (!DnsPacketReader.TryRead(datagram.Payload, out var records))
            return null;

        var instance = records
            .Where(record => record.Type == DnsRecordType.Reference && IsTvService(record.Name))
            .Select(record => record.Data.Target)
            .FirstOrDefault(target => target is not null);
        return instance is null ? null : Describe(instance, records, datagram.Source);
    }

    private static DiscoveredTv Describe(string instance, IReadOnlyList<DnsRecord> records, IpAddressV4 source)
    {
        var text = records
            .Where(record => record.Type == DnsRecordType.Text && string.Equals(record.Name, instance, StringComparison.OrdinalIgnoreCase))
            .SelectMany(record => record.Data.Text)
            .ToLookup(entry => entry.Key, entry => entry.Value, StringComparer.OrdinalIgnoreCase);
        var friendlyName = text[FriendlyNameKey].FirstOrDefault() ?? InstanceLabel(instance);
        var name = TvNaming.Choose(friendlyName, manufacturer: null, text[ModelKey].FirstOrDefault());
        return new DiscoveredTv(name, AddressOf(records, source), text[UuidKey].FirstOrDefault(), IsOnline: true);
    }

    private static IpAddressV4 AddressOf(IReadOnlyList<DnsRecord> records, IpAddressV4 fallback) =>
        records
            .Where(record => record.Type == DnsRecordType.Address && record.Data.Address?.AddressFamily == AddressFamily.InterNetwork)
            .Select(record => IpAddressV4.TryCreate(record.Data.Address?.ToString(), out var ip) ? ip : fallback)
            .FirstOrDefault(fallback);

    private static bool IsTvService(string recordName) =>
        ServiceNames.Contains(recordName, StringComparer.OrdinalIgnoreCase);

    private static string InstanceLabel(string instance)
    {
        var end = instance.IndexOf(InstanceSeparator, StringComparison.Ordinal);
        return end > 0 ? instance[..end] : instance;
    }
}
