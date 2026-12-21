using TvGameMode.Core.Domain;
using TvGameMode.Tv.Network.Discovery;
using TvGameMode.Tv.Network.Discovery.Mdns;
using TvGameMode.Tv.Tests.Support;

namespace TvGameMode.Tv.Tests.Discovery;

public sealed class MdnsTests
{
    private static readonly byte[] TvAddress = [192, 168, 1, 70];

    [Fact]
    public void Query_asks_for_both_service_types_on_the_mdns_group()
    {
        var probe = MdnsQueryBuilder.Create(MdnsServiceInterpreter.ServiceNames);

        probe.Target.ToString().ShouldBe("224.0.0.251:5353");
        probe.Payload[5].ShouldBe((byte)2);
        var first = DnsNameReader.Read(probe.Payload, 12);
        var second = DnsNameReader.Read(probe.Payload, first.Next + 4);
        (first.Name, second.Name).ShouldBe(("_androidtvremote2._tcp.local", "_googlecast._tcp.local"));
    }

    [Fact]
    public void Reader_follows_compression_pointers_and_reads_every_record_type()
    {
        var parsed = DnsPacketReader.TryRead(MdnsPackets.AndroidTv("Den TV", TvAddress), out var records);

        parsed.ShouldBeTrue();
        records.Select(record => record.Type).ShouldBe(
            [DnsRecordType.Reference, DnsRecordType.Service, DnsRecordType.Text, DnsRecordType.Address]);
        records[1].Name.ShouldBe("Den TV._androidtvremote2._tcp.local");
        records[1].Data.Target.ShouldBe("tv-host.local");
        records[2].Data.Text["bt"].ShouldBe("AA:BB:CC:DD:EE:FF");
        records[3].Data.Address.ShouldNotBeNull().ToString().ShouldBe("192.168.1.70");
    }

    [Fact]
    public void Truncated_packet_is_rejected_without_exception()
    {
        var packet = MdnsPackets.AndroidTv("Den TV", TvAddress);

        DnsPacketReader.TryRead(packet[..(packet.Length - 5)], out var records).ShouldBeFalse();
        records.ShouldBeEmpty();
    }

    [Fact]
    public void Self_referencing_compression_pointer_is_rejected()
    {
        byte[] packet = [0, 0, 0x84, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0xC0, 12, 0, 12, 0, 1];

        DnsPacketReader.TryRead(packet, out _).ShouldBeFalse();
    }

    [Fact]
    public void Android_tv_remote_announcement_uses_the_instance_label_as_name()
    {
        var tv = MdnsServiceInterpreter.Interpret(FakeDatagramExchange.From("192.168.1.99", MdnsPackets.AndroidTv("Den TV", TvAddress)));

        tv.ShouldNotBeNull();
        (tv.Name, tv.Ip.Value, tv.Platform, tv.Uuid).ShouldBe(("Den TV", "192.168.1.70", TvPlatform.Android, null));
    }

    [Fact]
    public void Google_cast_announcement_provides_friendly_name_and_uuid()
    {
        var tv = MdnsServiceInterpreter.Interpret(FakeDatagramExchange.From("192.168.1.70", MdnsPackets.Chromecast("Chromecast-1234", TvAddress)));

        tv.ShouldNotBeNull();
        (tv.Name, tv.Uuid).ShouldBe(("Living Room TV", "4c5d6e7f8091a2b3c4d5e6f708192a3b"));
    }

    [Fact]
    public void Announcement_of_another_service_is_ignored()
    {
        var packet = MdnsPackets.Announcement("_printer._tcp.local", "Office", TvAddress);

        MdnsServiceInterpreter.Interpret(FakeDatagramExchange.From("192.168.1.80", packet)).ShouldBeNull();
    }

    [Fact]
    public async Task Scanner_returns_each_address_once()
    {
        var packet = MdnsPackets.AndroidTv("Den TV", TvAddress);
        var exchange = new FakeDatagramExchange(FakeDatagramExchange.From("192.168.1.70", packet), FakeDatagramExchange.From("192.168.1.70", packet));

        var found = await new MdnsScanner(exchange).ScanAsync(CancellationToken.None);

        found.Count.ShouldBe(1);
        exchange.Probes.Single().Target.Port.ShouldBe(5353);
    }
}
