using TvGameMode.Core.Domain;
using TvGameMode.Platform.Display.Native;
using Windows.Win32.Devices.Display;

namespace TvGameMode.Platform.Display.Monitors;

internal static class MonitorCatalog
{
    public static IReadOnlyList<MonitorTarget> List()
    {
        var query = CcdQuery.Read(QUERY_DISPLAY_CONFIG_FLAGS.QDC_ALL_PATHS);
        if (!query.IsSuccess)
            return [];

        return
        [
            .. query.Value!.Paths
                .Where(path => path.targetInfo.targetAvailable)
                .GroupBy(path => PathKeys.Target(path))
                .Select(group => group.OrderByDescending(path => PathKeys.IsActive(path)).First())
                .Select(MonitorDescriber.Describe)
                .OfType<MonitorTarget>(),
        ];
    }

    public static MonitorTarget? Find(IReadOnlyList<MonitorTarget> monitors, MonitorId id) =>
        monitors.FirstOrDefault(monitor => monitor.Info.Id == id);
}
