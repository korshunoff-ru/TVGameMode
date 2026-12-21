using TvGameMode.Core.Display;
using TvGameMode.Core.Results;
using TvGameMode.Platform.Display.Monitors;
using TvGameMode.Platform.Display.Native;
using Windows.Win32.Devices.Display;

namespace TvGameMode.Platform.Display.Planning;

internal static class ModeAdjuster
{
    public static Result<CcdConfiguration> Adjust(CcdConfiguration active, DisplayConfiguration configuration, IReadOnlyList<MonitorTarget> monitors)
    {
        var primaryIndex = PathIndexOf(active, monitors, configuration.PrimaryMonitor);
        var targetIndex = PathIndexOf(active, monitors, configuration.TargetMonitor);
        if (primaryIndex < 0 || targetIndex < 0)
            return Result.Fail<CcdConfiguration>(new StepFailure(FailureKind.DisplayApplyFailed, "Monitor is not active"));

        var modes = (DISPLAYCONFIG_MODE_INFO[])active.Modes.Clone();
        if (configuration.Mode is { } videoMode)
            ApplyVideoMode(modes, active.Paths[targetIndex], videoMode);

        MovePrimaryToOrigin(modes, active.Paths[primaryIndex]);
        return Result.Ok(active with { Modes = modes });
    }

    private static int PathIndexOf(CcdConfiguration active, IReadOnlyList<MonitorTarget> monitors, TvGameMode.Core.Domain.MonitorId id) =>
        MonitorCatalog.Find(monitors, id) is { } monitor ? active.FindPathIndex(monitor.Target) : -1;

    private static void ApplyVideoMode(DISPLAYCONFIG_MODE_INFO[] modes, DISPLAYCONFIG_PATH_INFO path, VideoMode videoMode)
    {
        var width = (uint)videoMode.Resolution.Width;
        var height = (uint)videoMode.Resolution.Height;
        var source = (int)path.sourceInfo.modeInfoIdx;
        modes[source].sourceMode.width = width;
        modes[source].sourceMode.height = height;

        var target = (int)path.targetInfo.modeInfoIdx;
        ref var signal = ref modes[target].targetMode.targetVideoSignalInfo;
        signal.activeSize = new DISPLAYCONFIG_2DREGION { cx = width, cy = height };
        signal.vSyncFreq = RefreshRates.FromHertz(videoMode.RefreshHz, CcdConstants.RefreshMillisecondsScale);
    }

    private static void MovePrimaryToOrigin(DISPLAYCONFIG_MODE_INFO[] modes, DISPLAYCONFIG_PATH_INFO primaryPath)
    {
        var origin = modes[(int)primaryPath.sourceInfo.modeInfoIdx].sourceMode.position;
        for (var index = 0; index < modes.Length; index++)
        {
            if (modes[index].infoType != DISPLAYCONFIG_MODE_INFO_TYPE.DISPLAYCONFIG_MODE_INFO_TYPE_SOURCE)
                continue;

            modes[index].sourceMode.position.x -= origin.x;
            modes[index].sourceMode.position.y -= origin.y;
        }
    }
}
