namespace TvGameMode.Platform.Steam;

internal static class SteamExecutable
{
    public static string? Resolve(string? configuredPath)
    {
        var candidate = string.IsNullOrWhiteSpace(configuredPath) ? SteamRegistry.ReadExecutablePath() : configuredPath;
        return candidate is not null && File.Exists(candidate) ? candidate : null;
    }
}
