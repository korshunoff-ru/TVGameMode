using TvGameMode.Core.Domain;

namespace TvGameMode.Tv.AndroidAdb;

public sealed record AdbDevice(IpAddressV4 Ip, Port Port)
{
    public string Address => $"{Ip.Value}:{Port.Value}";
}
