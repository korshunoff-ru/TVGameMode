namespace TvGameMode.App.Hosting;

public static class StartupModes
{
    private const string MinimizedArgument = "--minimized";

    public static bool IsMinimizedStart(IEnumerable<string> arguments) =>
        arguments.Any(argument => string.Equals(argument, MinimizedArgument, StringComparison.OrdinalIgnoreCase));

    public static StartupMode For(bool isMinimizedStart, bool isTrayEnabled) =>
        (isMinimizedStart, isTrayEnabled) switch
        {
            (false, _) => StartupMode.ShowWindow,
            (true, true) => StartupMode.StayInTray,
            (true, false) => StartupMode.ShowMinimized,
        };
}
