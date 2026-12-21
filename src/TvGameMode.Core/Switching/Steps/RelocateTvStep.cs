using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Core.Switching.Steps;

public sealed class RelocateTvStep(TvRelocation relocation, ITvReachability reachability, TvControllerResolver resolver) : ISwitchStep
{
    public SwitchStepId Id => SwitchStepId.RelocateTv;

    public bool IsCritical => false;

    public bool AppliesTo(SwitchContext context) => context.Settings.SmartTv.IsControllable;

    public async Task<StepResult> ExecuteAsync(SwitchContext context, CancellationToken cancellationToken)
    {
        if (context.State.IsTvReachable)
            return StepResult.Success;

        var moved = await relocation.TryRelocateAsync(cancellationToken).ConfigureAwait(false);
        if (moved is null)
            return StepResult.Success;

        context.UseSettings(moved);
        var endpoint = resolver.EndpointFor(moved);
        context.State.IsTvReachable = await reachability.IsReachableAsync(endpoint, cancellationToken).ConfigureAwait(false);
        return StepResult.Success;
    }
}
