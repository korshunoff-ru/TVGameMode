using TvGameMode.Core.Display;
using TvGameMode.Core.Domain;
using TvGameMode.Platform.Display.Monitors;
using TvGameMode.Platform.Display.Native;
using Windows.Win32.Devices.Display;

namespace TvGameMode.Platform.Display;

internal static class DisplayStateReader
{
    public static DisplayState Read()
    {
        var active = CcdQuery.Read(QUERY_DISPLAY_CONFIG_FLAGS.QDC_ONLY_ACTIVE_PATHS);
        if (!active.IsSuccess)
            return new DisplayState([], null, false);

        var configuration = active.Value!;
        var monitors = MonitorCatalog.List();
        var activeMonitors = monitors.Where(monitor => configuration.FindPathIndex(monitor.Target) >= 0).ToList();
        var primary = activeMonitors.FirstOrDefault(monitor => IsAtOrigin(configuration, monitor.Target));
        return new DisplayState([.. activeMonitors.Select(monitor => monitor.Info.Id)], primary?.Info.Id, IsCloned(configuration));
    }

    private static bool IsAtOrigin(CcdConfiguration configuration, DeviceKey target)
    {
        var path = configuration.Paths[configuration.FindPathIndex(target)];
        var sourceMode = configuration.Modes[(int)path.sourceInfo.modeInfoIdx].sourceMode;
        return sourceMode.position is { x: 0, y: 0 };
    }

    private static bool IsCloned(CcdConfiguration configuration) =>
        configuration.Paths.GroupBy(path => PathKeys.Source(path)).Any(group => group.Count() > 1);
}
