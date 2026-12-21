using TvGameMode.Core.Results;

namespace TvGameMode.Core.Switching.Steps;

public sealed class TurnOffTvStep(TvControllerResolver resolver, TvCommandRunner runner, TvPairingRevoker revoker) : ISwitchStep
{
    public SwitchStepId Id => SwitchStepId.TurnOffTv;

    public bool IsCritical => false;

    public bool AppliesTo(SwitchContext context) =>
        context.Settings.SmartTv.IsControllable && context.Settings.SmartTv.TurnOffOnPc;

    public async Task<StepResult> ExecuteAsync(SwitchContext context, CancellationToken cancellationToken)
    {
        var controller = resolver.Resolve(context.Settings);
        var result = await runner
            .RunAsync(controller.Power.TurnOffAsync, TimeoutPolicy.TvPowerOffAttempts, cancellationToken)
            .ConfigureAwait(false);
        await revoker.RevokeIfRejectedAsync(result, context.Settings.SmartTv, cancellationToken).ConfigureAwait(false);
        return result;
    }
}
