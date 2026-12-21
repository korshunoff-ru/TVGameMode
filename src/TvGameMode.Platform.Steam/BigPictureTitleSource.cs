using System.Globalization;

namespace TvGameMode.Platform.Steam;

internal static class BigPictureTitleSource
{
    private const string LocalizationDirectory = @"steamui\localization";
    private const string FileNameFormat = "steamui_{0}-json.js";

    public static string? Read()
    {
        var directory = SteamRegistry.ReadInstallDirectory();
        var language = SteamRegistry.ReadLanguage();
        if (directory is null || language is null)
            return null;

        var fileName = string.Format(CultureInfo.InvariantCulture, FileNameFormat, language);
        return ReadTitle(Path.Combine(directory, LocalizationDirectory, fileName));
    }

    private static string? ReadTitle(string path)
    {
        try
        {
            return File.Exists(path) ? BigPictureTitleParser.Parse(File.ReadAllText(path)) : null;
        }
        catch (IOException)
        {
            return null;
        }
        catch (UnauthorizedAccessException)
        {
            return null;
        }
    }
}
