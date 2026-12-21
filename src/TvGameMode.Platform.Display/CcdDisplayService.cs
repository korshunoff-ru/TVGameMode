using Microsoft.Extensions.Logging;
using TvGameMode.Core.Display;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Platform.Display.Monitors;
using TvGameMode.Platform.Display.Native;
using TvGameMode.Platform.Display.Window;
using Windows.Win32.Devices.Display;

namespace TvGameMode.Platform.Display;

internal sealed class CcdDisplayService : IDisplayService, IDisposable
{
    private readonly DisplayApplier _applier;
    private readonly ILogger<CcdDisplayService> _logger;
    private readonly DisplayChangeWindow _changeWindow;

    public CcdDisplayService(DisplayApplier applier, ILogger<CcdDisplayService> logger)
    {
        _applier = applier;
        _logger = logger;
        _changeWindow = new DisplayChangeWindow(RaiseDisplaysChanged);
    }

    public event EventHandler? DisplaysChanged;

    public IReadOnlyList<MonitorInfo> ListMonitors() => [.. MonitorCatalog.List().Select(monitor => monitor.Info)];

    public DisplayState GetState() => DisplayStateReader.Read();

    public Result<DisplaySnapshot> CaptureSnapshot()
    {
        var active = CcdQuery.Read(QUERY_DISPLAY_CONFIG_FLAGS.QDC_ONLY_ACTIVE_PATHS);
        return active.IsSuccess
            ? Result.Ok(SnapshotCodec.Encode(active.Value!))
            : Result.Fail<DisplaySnapshot>(new StepFailure(FailureKind.SnapshotUnavailable, active.Failure.Subject));
    }

    public Task<StepResult> ApplyAsync(DisplayConfiguration configuration, CancellationToken cancellationToken) =>
        _applier.ApplyAsync(configuration, cancellationToken);

    public Task<StepResult> RestoreAsync(DisplaySnapshot snapshot, CancellationToken cancellationToken)
    {
        if (!SnapshotCodec.TryDecode(snapshot, out var configuration))
            return Task.FromResult(StepResult.Failed(new StepFailure(FailureKind.DisplayRestoreFailed, "Snapshot is malformed")));

        var result = CcdWriter.ApplyExactThenFlexible(configuration);
        _logger.LogInformation("Display snapshot restore finished with {Status}", result.Status);
        return Task.FromResult(result.IsFailed ? StepResult.Failed(new StepFailure(FailureKind.DisplayRestoreFailed, result.Failure?.Subject)) : result);
    }

    public void Dispose() => _changeWindow.Dispose();

    private void RaiseDisplaysChanged() => DisplaysChanged?.Invoke(this, EventArgs.Empty);
}
