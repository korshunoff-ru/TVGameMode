using TvGameMode.Core.Display;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.App.Placeholders;

public sealed class PlaceholderDisplayService(TimeProvider time) : IDisplayService
{
    private static readonly TimeSpan SimulatedLatency = TimeSpan.FromMilliseconds(400);

    private DisplayState _state = StateOf(DemoDevices.Monitors[0].Id);

    public event EventHandler? DisplaysChanged;

    public IReadOnlyList<MonitorInfo> ListMonitors() => DemoDevices.Monitors;

    public DisplayState GetState() => _state;

    public Result<DisplaySnapshot> CaptureSnapshot() => Result.Ok(new DisplaySnapshot(Array.Empty<byte>()));

    public async Task<StepResult> ApplyAsync(DisplayConfiguration configuration, CancellationToken cancellationToken)
    {
        await Task.Delay(SimulatedLatency, time, cancellationToken).ConfigureAwait(false);
        _state = StateFor(configuration);
        DisplaysChanged?.Invoke(this, EventArgs.Empty);
        return StepResult.Success;
    }

    public Task<StepResult> RestoreAsync(DisplaySnapshot snapshot, CancellationToken cancellationToken) =>
        Task.FromResult(StepResult.Success);

    private static DisplayState StateOf(MonitorId monitor) => new([monitor], monitor, false);

    private static DisplayState StateFor(DisplayConfiguration configuration) =>
        configuration.Topology switch
        {
            Topology.Internal => StateOf(configuration.PcMonitor),
            Topology.External => StateOf(configuration.TvMonitor),
            _ => new DisplayState(
                [configuration.PcMonitor, configuration.TvMonitor],
                configuration.PrimaryMonitor,
                configuration.Topology == Topology.Clone),
        };
}
