using TvGameMode.Core.Results;

namespace TvGameMode.Core.Switching.Steps;

public sealed class TurnOffTvStep(TvControllerResolver resolver, TvCommandRunner runner) : ISwitchStep
{
    public SwitchStepId Id => SwitchStepId.TurnOffTv;

    public bool IsCritical => false;

    public bool AppliesTo(SwitchContext context) =>
        context.Settings.SmartTv.IsControllable && context.Settings.SmartTv.TurnOffOnPc;

    public async Task<StepResult> ExecuteAsync(SwitchContext context, CancellationToken cancellationToken)
    {
        var controller = resolver.Resolve(context.Settings);
        return await runner
            .RunAsync(controller.Power.TurnOffAsync, TimeoutPolicy.TvPowerOffAttempts, cancellationToken)
            .ConfigureAwait(false);
    }
}
