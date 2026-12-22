using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Core.Switching.Steps;

public sealed class TurnOffMonitorStep(IMonitorPower monitor, TimeProvider time) : ISwitchStep
{
    public SwitchStepId Id => SwitchStepId.TurnOffMonitor;

    public bool IsCritical => false;

    public bool AppliesTo(SwitchContext context) =>
        context.Settings.SmartTv.IsStreaming && context.Settings.SmartTv.TurnOffPcMonitor;

    public async Task<StepResult> ExecuteAsync(SwitchContext context, CancellationToken cancellationToken)
    {
        if (context.State.IsStreamMissing)
            return StepResult.Success;

        await Task.Delay(TimeoutPolicy.MonitorOffDelay, time, cancellationToken).ConfigureAwait(false);
        return await monitor.TurnOffAsync(cancellationToken).ConfigureAwait(false);
    }
}
