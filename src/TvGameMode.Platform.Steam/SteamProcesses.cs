using System.Diagnostics;

namespace TvGameMode.Platform.Steam;

internal static class SteamProcesses
{
    private const string ClientProcessName = "steam";
    private const string WebHelperProcessName = "steamwebhelper";

    public static bool IsClientRunning() => CollectIds(ClientProcessName).Count > 0;

    public static HashSet<uint> CollectAllIds() =>
        [.. CollectIds(ClientProcessName), .. CollectIds(WebHelperProcessName)];

    private static List<uint> CollectIds(string processName)
    {
        var processes = Process.GetProcessesByName(processName);
        try
        {
            return [.. processes.Select(process => (uint)process.Id)];
        }
        finally
        {
            foreach (var process in processes)
                process.Dispose();
        }
    }
}
