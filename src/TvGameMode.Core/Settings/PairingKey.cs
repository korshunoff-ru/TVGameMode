using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Settings;

public readonly record struct PairingKey(TvPlatform Platform, IpAddressV4 Ip)
{
    private const char Separator = '@';

    public static bool TryParse(string? text, out PairingKey key)
    {
        key = default;
        if (text?.Split(Separator) is not [var platformText, var addressText])
            return false;

        if (!Enum.TryParse<TvPlatform>(platformText, ignoreCase: true, out var platform))
            return false;

        if (!Enum.IsDefined(platform) || !IpAddressV4.TryCreate(addressText, out var ip))
            return false;

        key = new PairingKey(platform, ip);
        return true;
    }

    public override string ToString() => $"{Platform.ToString().ToLowerInvariant()}{Separator}{Ip.Value}";
}
