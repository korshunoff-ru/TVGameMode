using System.Net;
using TvGameMode.Tv.Network.Wol;

namespace TvGameMode.Tv.Tests.Network;

public sealed class SubnetMathTests
{
    [Fact]
    public void Broadcast_is_computed_when_host_is_in_the_local_subnet()
    {
        var broadcast = SubnetMath.BroadcastIfSameSubnet(
            IPAddress.Parse("192.168.1.10"),
            IPAddress.Parse("255.255.255.0"),
            IPAddress.Parse("192.168.1.50"));

        broadcast.ShouldBe(IPAddress.Parse("192.168.1.255"));
    }

    [Fact]
    public void Broadcast_respects_narrow_masks()
    {
        var broadcast = SubnetMath.BroadcastIfSameSubnet(
            IPAddress.Parse("10.0.0.5"),
            IPAddress.Parse("255.255.255.240"),
            IPAddress.Parse("10.0.0.9"));

        broadcast.ShouldBe(IPAddress.Parse("10.0.0.15"));
    }

    [Fact]
    public void Broadcast_is_absent_when_host_is_in_another_subnet()
    {
        var broadcast = SubnetMath.BroadcastIfSameSubnet(
            IPAddress.Parse("192.168.1.10"),
            IPAddress.Parse("255.255.255.0"),
            IPAddress.Parse("192.168.2.50"));

        broadcast.ShouldBeNull();
    }
}
