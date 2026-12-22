using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Core.Switching.Steps;

public sealed class WakeMonitorStep(IMonitorPower monitor) : ISwitchStep
{
    public SwitchStepId Id => SwitchStepId.WakeMonitor;

    public bool IsCritical => false;

    public bool AppliesTo(SwitchContext context) =>
        context.Settings.SmartTv.IsStreaming && context.Settings.SmartTv.TurnOffPcMonitor;

    public Task<StepResult> ExecuteAsync(SwitchContext context, CancellationToken cancellationToken) =>
        monitor.TurnOnAsync(cancellationToken);
}
