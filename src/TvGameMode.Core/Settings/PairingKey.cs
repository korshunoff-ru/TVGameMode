using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Settings;

public readonly record struct PairingKey(IpAddressV4 Ip)
{
    private const string Prefix = "android@";

    public static bool TryParse(string? text, out PairingKey key)
    {
        key = default;
        if (text?.StartsWith(Prefix, StringComparison.Ordinal) != true || !IpAddressV4.TryCreate(text[Prefix.Length..], out var ip))
            return false;

        key = new PairingKey(ip);
        return true;
    }

    public override string ToString() => $"{Prefix}{Ip.Value}";
}
