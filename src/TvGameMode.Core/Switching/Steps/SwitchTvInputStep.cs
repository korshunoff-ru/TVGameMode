using TvGameMode.Core.Results;

namespace TvGameMode.Core.Switching.Steps;

public sealed class SwitchTvInputStep(TvInputCommand input) : ISwitchStep
{
    public SwitchStepId Id => SwitchStepId.SwitchTvInput;

    public bool IsCritical => false;

    public bool AppliesTo(SwitchContext context) => context.Settings.SmartTv.IsControllable;

    public Task<StepResult> ExecuteAsync(SwitchContext context, CancellationToken cancellationToken) =>
        input.SwitchToConfiguredHdmiAsync(context, cancellationToken);
}
