using System.Text.Json;
using System.Text.RegularExpressions;

namespace TvGameMode.Platform.Steam;

internal static partial class BigPictureTitleParser
{
    public static string? Parse(string localizationFile)
    {
        var match = TitleEntry().Match(localizationFile);
        if (!match.Success)
            return null;

        var title = Decode(match.Groups["value"].Value);
        return string.IsNullOrWhiteSpace(title) ? null : title;
    }

    private static string Decode(string escaped)
    {
        try
        {
            return JsonSerializer.Deserialize<string>($"\"{escaped}\"") ?? string.Empty;
        }
        catch (JsonException)
        {
            return string.Empty;
        }
    }

    [GeneratedRegex("""
        "SP_WindowTitle_BigPicture"\s*:\s*"(?<value>(?:[^"\\]|\\.)*)"
        """)]
    private static partial Regex TitleEntry();
}
