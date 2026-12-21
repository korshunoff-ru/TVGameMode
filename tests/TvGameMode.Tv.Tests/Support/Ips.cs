using TvGameMode.Core.Domain;

namespace TvGameMode.Tv.Tests.Support;

public static class Ips
{
    public static IpAddressV4 Parse(string text) =>
        IpAddressV4.TryCreate(text, out var ip) ? ip : throw new ArgumentException(text, nameof(text));

    public static MacAddress ParseMac(string text) =>
        MacAddress.TryCreate(text, out var mac) ? mac : throw new ArgumentException(text, nameof(text));

    public static Port ParsePort(int number) =>
        Port.TryCreate(number, out var port) ? port : throw new ArgumentOutOfRangeException(nameof(number));

    public static IpAddressV4 Tv => Parse("192.168.1.50");
}
