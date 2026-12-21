using TvGameMode.Core.Domain;
using TvGameMode.Core.Results;

namespace TvGameMode.Core.Switching.Steps;

public sealed class DisplayDelayStep(TimeProvider time) : ISwitchStep
{
    public SwitchStepId Id => SwitchStepId.DisplayDelay;

    public bool IsCritical => false;

    public bool AppliesTo(SwitchContext context) =>
        context.Target == Mode.Tv && context.Profile.DisplayDelay > TimeSpan.Zero;

    public async Task<StepResult> ExecuteAsync(SwitchContext context, CancellationToken cancellationToken)
    {
        await Task.Delay(context.Profile.DisplayDelay, time, cancellationToken).ConfigureAwait(false);
        return StepResult.Success;
    }
}
