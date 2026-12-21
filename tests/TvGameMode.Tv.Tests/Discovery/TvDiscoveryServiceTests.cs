using TvGameMode.Core.Domain;
using TvGameMode.Core.Tv;
using TvGameMode.Tv.Network.Arp;
using TvGameMode.Tv.Network.Discovery;
using TvGameMode.Tv.Network.Discovery.Mdns;
using TvGameMode.Tv.Network.Discovery.Ssdp;
using TvGameMode.Tv.Tests.Support;

namespace TvGameMode.Tv.Tests.Discovery;

public sealed class TvDiscoveryServiceTests
{
    private const string LgUuid = "a9c3c1c2-0f4b-4a2e-8a56-1d2c3e4f5a6b";

    private readonly FakeTextHttpClient _http = new();
    private readonly FakeArpTable _arp = new();
    private readonly FakeHostPinger _pinger = new() { IsAlive = false };

    [Fact]
    public async Task Discovery_merges_ssdp_and_mdns_results()
    {
        var service = CreateService(
            FakeDatagramExchange.From("192.168.1.50", RecordedSsdp.LgResponse),
            FakeDatagramExchange.From("192.168.1.70", MdnsPackets.AndroidTv("Den TV", [192, 168, 1, 70])));

        var found = await service.DiscoverAsync(CancellationToken.None);

        found.Select(tv => (tv.Ip.Value, tv.Platform)).Order().ShouldBe(
            [("192.168.1.50", TvPlatform.Webos), ("192.168.1.70", TvPlatform.Android)]);
    }

    [Fact]
    public void Same_address_found_twice_keeps_one_card_with_the_uuid()
    {
        var withoutUuid = new DiscoveredTv("A", Ips.Tv, TvPlatform.Webos, null, true);
        var withUuid = new DiscoveredTv("B", Ips.Tv, TvPlatform.Webos, LgUuid, true);

        var merged = DiscoveredTvMerger.Merge([withoutUuid, withUuid]);

        merged.Single().ShouldBe(withoutUuid with { Uuid = LgUuid });
    }

    [Fact]
    public async Task Tv_is_found_by_uuid_regardless_of_prefix_and_case()
    {
        var service = CreateService(FakeDatagramExchange.From("192.168.1.50", RecordedSsdp.LgResponse));

        var found = await service.FindAsync(new TvIdentity("UUID:" + LgUuid.ToUpperInvariant(), null), CancellationToken.None);

        found?.Ip.ShouldBe(Ips.Tv);
    }

    [Fact]
    public async Task Tv_is_found_by_mac_when_uuid_is_unknown()
    {
        _arp.Entries["192.168.1.50"] = Ips.ParseMac("AA:BB:CC:DD:EE:01");
        _arp.Entries["192.168.1.60"] = Ips.ParseMac("AA:BB:CC:DD:EE:02");
        var service = CreateService(
            FakeDatagramExchange.From("192.168.1.50", RecordedSsdp.LgResponse),
            FakeDatagramExchange.From("192.168.1.60", RecordedSsdp.SamsungResponse));

        var found = await service.FindAsync(new TvIdentity(null, Ips.ParseMac("AA:BB:CC:DD:EE:02")), CancellationToken.None);

        found?.Ip.Value.ShouldBe("192.168.1.60");
    }

    [Fact]
    public async Task Unknown_tv_is_not_found()
    {
        var service = CreateService(FakeDatagramExchange.From("192.168.1.50", RecordedSsdp.LgResponse));

        var found = await service.FindAsync(new TvIdentity("other", Ips.ParseMac("AA:BB:CC:DD:EE:09")), CancellationToken.None);

        found.ShouldBeNull();
    }

    [Fact]
    public async Task Mac_is_resolved_through_the_arp_table()
    {
        _arp.Entries["192.168.1.50"] = Ips.ParseMac("AA:BB:CC:DD:EE:01");

        var mac = await CreateService().ResolveMacAsync(Ips.Tv, CancellationToken.None);

        mac.ShouldBe(Ips.ParseMac("AA:BB:CC:DD:EE:01"));
    }

    private TvDiscoveryService CreateService(params Datagram[] responses)
    {
        var ssdpResponses = responses.Where(datagram => System.Text.Encoding.UTF8.GetString(datagram.Payload).StartsWith("HTTP", StringComparison.Ordinal));
        var mdnsResponses = responses.Except(ssdpResponses);
        var ssdp = new SsdpScanner(new FakeDatagramExchange([.. ssdpResponses]), _http);
        var mdns = new MdnsScanner(new FakeDatagramExchange([.. mdnsResponses]));
        return new TvDiscoveryService(ssdp, mdns, new ArpMacResolver(_arp, _pinger));
    }
}
