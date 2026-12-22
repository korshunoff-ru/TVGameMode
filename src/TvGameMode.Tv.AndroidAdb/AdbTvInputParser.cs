using System.Globalization;
using System.Text.RegularExpressions;

namespace TvGameMode.Tv.AndroidAdb;

public static partial class AdbTvInputParser
{
    private const string IdGroup = "id";
    private const string NumberGroup = "number";

    public static AdbTvInputs Parse(string dump)
    {
        var hdmiInputIds = HdmiInputPattern()
            .Matches(dump)
            .GroupBy(match => int.Parse(match.Groups[NumberGroup].Value, CultureInfo.InvariantCulture))
            .ToDictionary(group => group.Key, group => group.First().Groups[IdGroup].Value);
        var sessionInputIds = SessionInputPattern().Matches(dump).Select(match => match.Groups[IdGroup].Value).ToList();
        return new AdbTvInputs(hdmiInputIds, sessionInputIds);
    }

    [GeneratedRegex(@"TvInputInfo\{id=(?<id>[^,\s]+),.*?mLabel=HDMI (?<number>\d+),")]
    private static partial Regex HdmiInputPattern();

    [GeneratedRegex(@"^\s+inputId: (?<id>\S+)\s*$", RegexOptions.Multiline)]
    private static partial Regex SessionInputPattern();
}
