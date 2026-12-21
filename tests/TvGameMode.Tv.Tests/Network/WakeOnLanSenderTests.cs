using System.Net;
using TvGameMode.Core.Results;
using TvGameMode.Tv.Network.Wol;
using TvGameMode.Tv.Tests.Support;

namespace TvGameMode.Tv.Tests.Network;

public sealed class WakeOnLanSenderTests
{
    private static readonly TimeSpan PacketInterval = TimeSpan.FromMilliseconds(100);

    private readonly FakeUdpSender _udp = new();
    private readonly DrivenTimeProvider _time = new();

    [Fact]
    public async Task Magic_packet_is_sent_three_times_to_global_and_subnet_broadcast()
    {
        var sender = CreateSender(IPAddress.Parse("192.168.1.255"));

        var result = await _time.DriveAsync(
            sender.SendAsync(Ips.ParseMac("AA:BB:CC:DD:EE:01"), Ips.Tv, CancellationToken.None),
            PacketInterval);

        result.IsSuccess.ShouldBeTrue();
        _udp.Sent.Count.ShouldBe(6);
        _udp.Sent.Select(sent => sent.Target.ToString()).Distinct().Order()
            .ShouldBe(["192.168.1.255:9", "255.255.255.255:9"]);
        _udp.Sent.ShouldAllBe(sent => sent.Payload.Length == WakeOnLanPacket.Length);
    }

    [Fact]
    public async Task Packets_are_spaced_by_one_hundred_milliseconds()
    {
        var sender = CreateSender(null);

        var pending = sender.SendAsync(Ips.ParseMac("AA:BB:CC:DD:EE:01"), Ips.Tv, CancellationToken.None);
        await Task.Yield();

        _udp.Sent.Count.ShouldBe(1);
        await _time.DriveAsync(pending, PacketInterval);
        _udp.Sent.Count.ShouldBe(3);
    }

    [Fact]
    public async Task Subnet_broadcast_is_skipped_when_it_equals_the_global_one()
    {
        var sender = CreateSender(IPAddress.Broadcast);

        await _time.DriveAsync(sender.SendAsync(Ips.ParseMac("AA:BB:CC:DD:EE:01"), Ips.Tv, CancellationToken.None), PacketInterval);

        _udp.Sent.Count.ShouldBe(3);
    }

    [Fact]
    public async Task Failure_is_reported_when_no_packet_could_be_sent()
    {
        _udp.ShouldFail = true;
        var sender = CreateSender(null);

        var result = await _time.DriveAsync(sender.SendAsync(Ips.ParseMac("AA:BB:CC:DD:EE:01"), Ips.Tv, CancellationToken.None), PacketInterval);

        result.Failure?.Kind.ShouldBe(FailureKind.WakeOnLanFailed);
    }

    private WakeOnLanSender CreateSender(IPAddress? subnetBroadcast) =>
        new(_udp, new WakeOnLanTargets(new FakeBroadcastAddressSource(subnetBroadcast)), _time);
}
