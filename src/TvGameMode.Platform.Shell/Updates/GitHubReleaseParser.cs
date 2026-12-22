using System.Text.Json;
using TvGameMode.Core.Updates;

namespace TvGameMode.Platform.Shell.Updates;

public static class GitHubReleaseParser
{
    private const string PackageSuffix = "-portable-win-x64.zip";
    private const string ChecksumSuffix = PackageSuffix + ".sha256";

    public static IReadOnlyList<Release> Parse(string json)
    {
        using var document = JsonDocument.Parse(json);
        return [.. document.RootElement.EnumerateArray().Where(release => !release.GetProperty("draft").GetBoolean()).Select(ReadRelease).OfType<Release>()];
    }

    private static Release? ReadRelease(JsonElement release)
    {
        var version = ReleaseVersion.Parse(release.GetProperty("tag_name").GetString());
        var package = FindAsset(release, PackageSuffix);
        var checksum = FindAsset(release, ChecksumSuffix);
        return version is null || package is null || checksum is null ? null : new Release(version, package, checksum);
    }

    private static Uri? FindAsset(JsonElement release, string suffix) =>
        release.GetProperty("assets").EnumerateArray()
            .Where(asset => asset.GetProperty("name").GetString()?.EndsWith(suffix, StringComparison.OrdinalIgnoreCase) == true)
            .Select(asset => asset.GetProperty("browser_download_url").GetString())
            .Select(address => Uri.TryCreate(address, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps ? uri : null)
            .FirstOrDefault();
}
