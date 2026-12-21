using TvGameMode.Core.Domain;
using TvGameMode.Tv.Network.Arp;
using TvGameMode.Tv.Tests.Support;

namespace TvGameMode.Tv.Tests.Network;

public sealed class ArpMacResolverTests
{
    private readonly FakeArpTable _table = new();
    private readonly FakeHostPinger _pinger = new();

    [Fact]
    public async Task Known_entry_is_returned_without_pinging()
    {
        _table.Entries[Ips.Tv.Value] = Ips.ParseMac("AA:BB:CC:DD:EE:01");

        var mac = await CreateResolver().ResolveAsync(Ips.Tv, CancellationToken.None);

        mac.ShouldBe(Ips.ParseMac("AA:BB:CC:DD:EE:01"));
        _pinger.PingCount.ShouldBe(0);
    }

    [Fact]
    public async Task Missing_entry_is_looked_up_again_after_the_host_answers_a_ping()
    {
        _pinger.OnPing = () => _table.Entries[Ips.Tv.Value] = Ips.ParseMac("AA:BB:CC:DD:EE:02");

        var mac = await CreateResolver().ResolveAsync(Ips.Tv, CancellationToken.None);

        mac.ShouldBe(Ips.ParseMac("AA:BB:CC:DD:EE:02"));
    }

    [Fact]
    public async Task Mac_is_absent_when_the_host_does_not_answer()
    {
        _pinger.IsAlive = false;

        MacAddress? mac = await CreateResolver().ResolveAsync(Ips.Tv, CancellationToken.None);

        mac.ShouldBeNull();
    }

    private ArpMacResolver CreateResolver() => new(_table, _pinger);
}
