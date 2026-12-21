using TvGameMode.Core.Domain;
using TvGameMode.Core.Tv;

namespace TvGameMode.App.Placeholders;

internal static class DemoTelevisions
{
    public static IReadOnlyList<DiscoveredTv> All { get; } =
    [
        Create("LG OLED C3", "192.168.1.42", TvPlatform.Webos, "demo-uuid-lg", isOnline: true),
        Create("Samsung QN90C", "192.168.1.55", TvPlatform.Tizen, "demo-uuid-samsung", isOnline: false),
        Create("Sony Bravia 55", "192.168.1.61", TvPlatform.Android, "demo-uuid-sony", isOnline: true),
    ];

    private static DiscoveredTv Create(string name, string ip, TvPlatform platform, string uuid, bool isOnline) =>
        IpAddressV4.TryCreate(ip, out var address)
            ? new DiscoveredTv(name, address, platform, uuid, isOnline)
            : throw new ArgumentException(ip, nameof(ip));
}
