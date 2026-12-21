using TvGameMode.Core.Display;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Core.Tests.Support.Fakes;

public sealed class FakeDisplayService(CallLog? log = null) : IDisplayService
{
    public event EventHandler? DisplaysChanged;

    public IReadOnlyList<MonitorInfo> Monitors { get; set; } = [];

    public DisplayState State { get; set; } = new([], null, false);

    public Result<DisplaySnapshot> Snapshot { get; set; } = Result.Ok(new DisplaySnapshot(new byte[] { 1 }));

    public StepResult ApplyResult { get; set; } = StepResult.Success;

    public StepResult RestoreResult { get; set; } = StepResult.Success;

    public TaskCompletionSource? ApplyGate { get; set; }

    public TaskCompletionSource ApplyReached { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public List<DisplayConfiguration> Applied { get; } = [];

    public List<DisplaySnapshot> Restored { get; } = [];

    public ManualResetEventSlim? BlockingList { get; set; }

    public IReadOnlyList<MonitorInfo> ListMonitors()
    {
        BlockingList?.Wait();
        return Monitors;
    }

    public DisplayState GetState() => State;

    public ManualResetEventSlim? BlockingSnapshot { get; set; }

    public Result<DisplaySnapshot> CaptureSnapshot()
    {
        log?.Record("display.snapshot");
        BlockingSnapshot?.Wait();
        return Snapshot;
    }

    public async Task<StepResult> ApplyAsync(DisplayConfiguration configuration, CancellationToken cancellationToken)
    {
        log?.Record("display.apply");
        Applied.Add(configuration);
        ApplyReached.TrySetResult();
        if (ApplyGate is not null)
            await ApplyGate.Task.WaitAsync(cancellationToken);

        return ApplyResult;
    }

    public Task<StepResult> RestoreAsync(DisplaySnapshot snapshot, CancellationToken cancellationToken)
    {
        log?.Record("display.restore");
        Restored.Add(snapshot);
        return Task.FromResult(RestoreResult);
    }

    public void RaiseDisplaysChanged() => DisplaysChanged?.Invoke(this, EventArgs.Empty);
}
