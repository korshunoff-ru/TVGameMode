using TvGameMode.Core.Results;

namespace TvGameMode.Core.Switching.Steps;

public sealed class SwitchTvInputStep(TvControllerResolver resolver, TvCommandRunner runner, TvPairingRevoker revoker) : ISwitchStep
{
    public SwitchStepId Id => SwitchStepId.SwitchTvInput;

    public bool IsCritical => false;

    public bool AppliesTo(SwitchContext context) => context.Settings.SmartTv.IsControllable;

    public async Task<StepResult> ExecuteAsync(SwitchContext context, CancellationToken cancellationToken)
    {
        if (!context.State.IsTvReachable)
            return StepResult.Success;

        var controller = resolver.Resolve(context.Settings);
        var hdmiInput = context.Settings.SmartTv.HdmiInput;
        var result = await runner
            .RunAsync(token => controller.Input.SwitchToHdmiAsync(hdmiInput, token), TimeoutPolicy.TvInputAttempts, cancellationToken)
            .ConfigureAwait(false);
        await revoker.RevokeIfRejectedAsync(result, context.Settings.SmartTv, cancellationToken).ConfigureAwait(false);
        return result;
    }
}
