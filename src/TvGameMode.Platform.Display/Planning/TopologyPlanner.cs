using TvGameMode.Core.Display;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Results;
using TvGameMode.Platform.Display.Monitors;
using TvGameMode.Platform.Display.Native;
using Windows.Win32.Devices.Display;

namespace TvGameMode.Platform.Display.Planning;

internal static class TopologyPlanner
{
    public static Result<CcdConfiguration> Plan(DisplayConfiguration configuration, IReadOnlyList<MonitorTarget> monitors, CcdConfiguration allPaths)
    {
        var required = RequiredMonitors(configuration);
        var targets = required.Select(id => MonitorCatalog.Find(monitors, id)).ToList();
        if (targets.FindIndex(target => target is null) is var missing and >= 0)
            return Failure(FailureKind.DisplayNotFound, required[missing].Value);

        var candidates = targets.Select(target => CandidatePaths(target!, allPaths)).ToList();
        var chosen = configuration.Topology == Topology.Clone ? SourceAssignment.Shared(candidates) : SourceAssignment.Distinct(candidates);
        return chosen is null
            ? Failure(FailureKind.DisplayApplyFailed, "No source assignment for the requested topology")
            : Result.Ok(new CcdConfiguration([.. chosen.Select(ActivatedCopy)], []));
    }

    private static IReadOnlyList<MonitorId> RequiredMonitors(DisplayConfiguration configuration) =>
        configuration.Topology switch
        {
            Topology.Internal => [configuration.PcMonitor],
            Topology.External => [configuration.TvMonitor],
            _ => [configuration.PcMonitor, configuration.TvMonitor],
        };

    private static DISPLAYCONFIG_PATH_INFO[] CandidatePaths(MonitorTarget target, CcdConfiguration allPaths) =>
        [.. allPaths.Paths.Where(path => PathKeys.Target(path) == target.Target).OrderByDescending(path => PathKeys.IsActive(path))];

    private static DISPLAYCONFIG_PATH_INFO ActivatedCopy(DISPLAYCONFIG_PATH_INFO path)
    {
        var copy = path;
        copy.flags |= CcdConstants.PathActive;
        copy.sourceInfo.modeInfoIdx = CcdConstants.ModeIndexInvalid;
        copy.targetInfo.modeInfoIdx = CcdConstants.ModeIndexInvalid;
        copy.targetInfo.refreshRate = default;
        return copy;
    }

    private static Result<CcdConfiguration> Failure(FailureKind kind, string subject) =>
        Result.Fail<CcdConfiguration>(new StepFailure(kind, subject));
}
