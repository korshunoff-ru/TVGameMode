using TvGameMode.Core.Results;

namespace TvGameMode.Core.Switching.Steps;

public sealed class WakeTvStep(TvControllerResolver resolver, TvCommandRunner runner) : ISwitchStep
{
    public SwitchStepId Id => SwitchStepId.WakeTv;

    public bool IsCritical => false;

    public bool AppliesTo(SwitchContext context) => context.Settings.SmartTv.IsControllable;

    public async Task<StepResult> ExecuteAsync(SwitchContext context, CancellationToken cancellationToken)
    {
        if (!context.State.IsTvReachable)
            return StepResult.Success;

        var controller = resolver.Resolve(context.Settings);
        return await runner
            .RunAsync(controller.WakeUp.WakeUpAsync, TimeoutPolicy.TvWakeUpAttempts, cancellationToken)
            .ConfigureAwait(false);
    }
}
