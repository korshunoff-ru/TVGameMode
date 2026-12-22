using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Core.Tv;

namespace TvGameMode.Core.Switching.Steps;

public sealed class CaptureTvSourceStep(TvControllerResolver resolver, TvCommandRunner runner, ISettingsStore store) : ISwitchStep
{
    private const int CaptureAttempts = 1;

    public SwitchStepId Id => SwitchStepId.CaptureTvSource;

    public bool IsCritical => false;

    public bool AppliesTo(SwitchContext context) =>
        context.Settings.SmartTv.IsControllable
        && (context.Settings.LastMode != Mode.Tv || context.Settings.PreviousTvSource is null);

    public async Task<StepResult> ExecuteAsync(SwitchContext context, CancellationToken cancellationToken)
    {
        TvSource? captured = null;
        var result = StepResult.Success;
        if (context.State.IsTvReachable)
        {
            var control = resolver.Resolve(context.Settings).Source;
            result = await runner.RunAsync(async token =>
            {
                var reading = await control.CaptureAsync(token).ConfigureAwait(false);
                captured = reading.Value;
                return reading.IsSuccess ? StepResult.Success : StepResult.Failed(reading.Failure);
            }, CaptureAttempts, cancellationToken).ConfigureAwait(false);
        }

        await store.UpdateAsync(current => current with { PreviousTvSource = captured }, cancellationToken).ConfigureAwait(false);
        return result;
    }
}
