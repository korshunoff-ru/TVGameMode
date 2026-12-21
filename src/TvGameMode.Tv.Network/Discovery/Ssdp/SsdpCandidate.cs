using System.Text.RegularExpressions;
using TvGameMode.Core.Domain;

namespace TvGameMode.Tv.Network.Discovery.Ssdp;

public sealed partial record SsdpCandidate(IpAddressV4 Ip, TvPlatform Platform, string? Uuid, Uri? DescriptionLocation)
{
    public static SsdpCandidate From(SsdpResponse response, TvPlatform platform) =>
        new(response.Source, platform, UuidFrom(response.Header("USN")), LocationFrom(response.Header("LOCATION")));

    private static string? UuidFrom(string? usn)
    {
        var match = usn is null ? null : UuidPattern().Match(usn);
        return match is { Success: true } ? match.Groups[1].Value : null;
    }

    private static Uri? LocationFrom(string? location) =>
        Uri.TryCreate(location, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttp ? uri : null;

    [GeneratedRegex("uuid:([0-9A-Za-z-]+)", RegexOptions.IgnoreCase)]
    private static partial Regex UuidPattern();
}
