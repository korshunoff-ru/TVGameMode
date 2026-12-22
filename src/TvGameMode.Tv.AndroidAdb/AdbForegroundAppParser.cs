using System.Text.RegularExpressions;

namespace TvGameMode.Tv.AndroidAdb;

public static partial class AdbForegroundAppParser
{
    private const string PackageGroup = "package";

    public static string? Parse(string dump) =>
        ResumedActivityPattern().Match(dump) is { Success: true } match ? match.Groups[PackageGroup].Value : null;

    [GeneratedRegex(@"(?:topResumedActivity|mResumedActivity)[=:]\s*ActivityRecord\{\S+ \S+ (?<package>[A-Za-z0-9_.]+)/")]
    private static partial Regex ResumedActivityPattern();
}
