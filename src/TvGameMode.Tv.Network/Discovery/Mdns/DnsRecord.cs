namespace TvGameMode.Tv.Network.Discovery.Mdns;

public sealed record DnsRecord(string Name, DnsRecordType Type, DnsRecordData Data);
