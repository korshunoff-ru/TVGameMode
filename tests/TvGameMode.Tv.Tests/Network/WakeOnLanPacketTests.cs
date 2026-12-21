using TvGameMode.Tv.Network.Wol;
using TvGameMode.Tv.Tests.Support;

namespace TvGameMode.Tv.Tests.Network;

public sealed class WakeOnLanPacketTests
{
    [Fact]
    public void Packet_has_six_sync_bytes_and_sixteen_mac_repeats()
    {
        var packet = WakeOnLanPacket.Create(Ips.ParseMac("AA:BB:CC:DD:EE:01"));

        packet.Length.ShouldBe(102);
        packet[..6].ShouldAllBe(value => value == 0xFF);
        for (var repeat = 0; repeat < 16; repeat++)
            packet[(6 + (repeat * 6))..(12 + (repeat * 6))].ShouldBe([0xAA, 0xBB, 0xCC, 0xDD, 0xEE, 0x01]);
    }

    [Fact]
    public void Packet_accepts_mac_written_with_dashes()
    {
        var packet = WakeOnLanPacket.Create(Ips.ParseMac("aa-bb-cc-dd-ee-01"));

        packet[6..12].ShouldBe([0xAA, 0xBB, 0xCC, 0xDD, 0xEE, 0x01]);
    }
}
