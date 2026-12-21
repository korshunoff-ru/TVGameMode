using Microsoft.Extensions.Logging;
using TvGameMode.Core.Display;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Results;
using TvGameMode.Platform.Display.Monitors;
using TvGameMode.Platform.Display.Native;
using TvGameMode.Platform.Display.Planning;
using Windows.Win32.Devices.Display;

namespace TvGameMode.Platform.Display;

internal sealed class DisplayApplier(TimeProvider time, ILogger<DisplayApplier> logger)
{
    private static readonly TimeSpan SettleDelay = TimeSpan.FromSeconds(1);

    public async Task<StepResult> ApplyAsync(DisplayConfiguration configuration, CancellationToken cancellationToken)
    {
        var monitors = MonitorCatalog.List();
        var topology = ApplyTopology(configuration, monitors);
        if (topology.Failure?.Kind == FailureKind.DisplayNotFound)
            return topology;

        if (topology.IsFailed)
            return await UseFallbackAsync(configuration, topology, cancellationToken).ConfigureAwait(false);

        await Task.Delay(SettleDelay, time, cancellationToken).ConfigureAwait(false);
        var layout = ApplyLayout(configuration, monitors);
        await Task.Delay(SettleDelay, time, cancellationToken).ConfigureAwait(false);
        var hdr = ApplyHdr(configuration, monitors);
        return new[] { layout, hdr }.FirstOrDefault(result => !result.IsSuccess) ?? StepResult.Success;
    }

    private static StepResult ApplyTopology(DisplayConfiguration configuration, IReadOnlyList<MonitorTarget> monitors)
    {
        var allPaths = CcdQuery.Read(QUERY_DISPLAY_CONFIG_FLAGS.QDC_ALL_PATHS);
        if (!allPaths.IsSuccess)
            return StepResult.Failed(allPaths.Failure);

        var plan = TopologyPlanner.Plan(configuration, monitors, allPaths.Value!);
        return plan.IsSuccess ? CcdWriter.Apply(plan.Value!, CcdConstants.TopologyFlags) : StepResult.Failed(plan.Failure);
    }

    private StepResult ApplyLayout(DisplayConfiguration configuration, IReadOnlyList<MonitorTarget> monitors)
    {
        var active = CcdQuery.Read(QUERY_DISPLAY_CONFIG_FLAGS.QDC_ONLY_ACTIVE_PATHS);
        var adjusted = active.IsSuccess ? ModeAdjuster.Adjust(active.Value!, configuration, monitors) : Result.Fail<CcdConfiguration>(active.Failure);
        if (!adjusted.IsSuccess)
            return StepResult.Warning(adjusted.Failure);

        var result = CcdWriter.Apply(adjusted.Value!, CcdConstants.FlexibleFlags);
        return result.IsSuccess || configuration.Mode is null ? Downgrade(result) : ApplyLegacyMode(configuration, monitors);
    }

    private StepResult ApplyLegacyMode(DisplayConfiguration configuration, IReadOnlyList<MonitorTarget> monitors)
    {
        logger.LogWarning("CCD mode change failed for {Monitor}, using ChangeDisplaySettingsEx", configuration.TargetMonitor.Value);
        var gdiName = FindGdiName(configuration.TargetMonitor, monitors);
        return gdiName is null
            ? StepResult.Warning(new StepFailure(FailureKind.DisplayApplyFailed, "Video mode"))
            : LegacyModeSetter.Apply(gdiName, configuration.Mode!.Value);
    }

    private static string? FindGdiName(MonitorId id, IReadOnlyList<MonitorTarget> monitors)
    {
        var active = CcdQuery.Read(QUERY_DISPLAY_CONFIG_FLAGS.QDC_ONLY_ACTIVE_PATHS);
        if (!active.IsSuccess || MonitorCatalog.Find(monitors, id) is not { } target)
            return null;

        var index = active.Value!.FindPathIndex(target.Target);
        return index < 0 ? null : GdiSourceNames.Find(PathKeys.Source(active.Value.Paths[index]));
    }

    private static StepResult ApplyHdr(DisplayConfiguration configuration, IReadOnlyList<MonitorTarget> monitors) =>
        MonitorCatalog.Find(monitors, configuration.TargetMonitor) is { } target
            ? HdrController.Apply(configuration.Hdr, target.Target)
            : StepResult.Warning(new StepFailure(FailureKind.DisplayNotFound, configuration.TargetMonitor.Value));

    private async Task<StepResult> UseFallbackAsync(DisplayConfiguration configuration, StepResult failedTopology, CancellationToken cancellationToken)
    {
        logger.LogWarning("Topology {Topology} failed with {Reason}, falling back to DisplaySwitch.exe", configuration.Topology, failedTopology.Failure?.Subject);
        return await DisplaySwitchFallback.RunAsync(configuration.Topology, cancellationToken).ConfigureAwait(false);
    }

    private static StepResult Downgrade(StepResult result) =>
        result.IsFailed ? StepResult.Warning(result.Failure!) : result;
}
