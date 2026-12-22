using System.Xml.Linq;
using TvGameMode.Core.Updates;

namespace TvGameMode.Platform.Shell.Updates;

public static class GitHubReleaseParser
{
    private const string PagePath = "/releases/tag/";
    private const string DownloadPath = "/releases/download/";
    private const string ChecksumSuffix = ".sha256";
    private const char TagPrefix = 'v';
    private static readonly XNamespace Atom = "http://www.w3.org/2005/Atom";

    public static IReadOnlyList<Release> Parse(string feed) =>
        [.. XDocument.Parse(feed).Descendants(Atom + "entry").Select(ReadRelease).OfType<Release>()];

    private static Release? ReadRelease(XElement entry)
    {
        var page = entry.Element(Atom + "link")?.Attribute("href")?.Value;
        if (page?.Split(PagePath) is not [var project, var tag] || ReleaseVersion.Parse(tag) is not { } version)
            return null;

        var package = $"{project}{DownloadPath}{tag}/TvGameMode-{tag.TrimStart(TagPrefix)}-portable-win-x64.zip";
        return IsSecure(package) ? new Release(version, new Uri(package), new Uri(package + ChecksumSuffix)) : null;
    }

    private static bool IsSecure(string address) =>
        Uri.TryCreate(address, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps;
}
