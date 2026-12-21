using Microsoft.Win32;

namespace TvGameMode.Platform.Steam;

internal static class SteamRegistry
{
    private const string KeyPath = @"Software\Valve\Steam";
    private const string ExecutableValueName = "SteamExe";

    public static string? ReadExecutablePath()
    {
        using var key = Registry.CurrentUser.OpenSubKey(KeyPath);
        return key?.GetValue(ExecutableValueName) is string path && path.Length > 0 ? Path.GetFullPath(path) : null;
    }
}
