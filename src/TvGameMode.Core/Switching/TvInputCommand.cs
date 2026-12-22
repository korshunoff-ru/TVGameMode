using TvGameMode.Core.Results;

namespace TvGameMode.Core.Switching;

public sealed class TvInputCommand(TvControllerResolver resolver, TvCommandRunner runner, TvPairingRevoker revoker)
{
    public async Task<StepResult> SwitchToConfiguredHdmiAsync(SwitchContext context, CancellationToken cancellationToken)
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
