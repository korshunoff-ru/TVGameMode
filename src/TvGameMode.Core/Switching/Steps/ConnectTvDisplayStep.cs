using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Core.Switching.Steps;

public sealed class ConnectTvDisplayStep(TvInputCommand input, IDisplayService displays) : ISwitchStep
{
    public SwitchStepId Id => SwitchStepId.ConnectTvDisplay;

    public bool IsCritical => false;

    public bool AppliesTo(SwitchContext context) =>
        context.Settings.SmartTv.IsControllable
        && MonitorAvailability.FindMissing(context.Settings.Displays, context.Profile.Topology, displays.ListMonitors()) is not null;

    public Task<StepResult> ExecuteAsync(SwitchContext context, CancellationToken cancellationToken) =>
        input.SwitchToConfiguredHdmiAsync(context, cancellationToken);
}
