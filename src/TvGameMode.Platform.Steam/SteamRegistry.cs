using Microsoft.Win32;

namespace TvGameMode.Platform.Steam;

internal static class SteamRegistry
{
    private const string KeyPath = @"Software\Valve\Steam";
    private const string ExecutableValueName = "SteamExe";
    private const string LanguageValueName = "Language";

    public static string? ReadExecutablePath() =>
        ReadText(ExecutableValueName) is { } path ? Path.GetFullPath(path) : null;

    public static string? ReadInstallDirectory() =>
        ReadExecutablePath() is { } executable ? Path.GetDirectoryName(executable) : null;

    public static string? ReadLanguage() => ReadText(LanguageValueName);

    private static string? ReadText(string valueName)
    {
        using var key = Registry.CurrentUser.OpenSubKey(KeyPath);
        return key?.GetValue(valueName) is string { Length: > 0 } text ? text : null;
    }
}
