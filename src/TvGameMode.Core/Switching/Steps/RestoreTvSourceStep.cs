using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Core.Switching.Steps;

public sealed class RestoreTvSourceStep(TvControllerResolver resolver, TvCommandRunner runner, ISettingsStore store) : ISwitchStep
{
    public SwitchStepId Id => SwitchStepId.RestoreTvSource;

    public bool IsCritical => false;

    public bool AppliesTo(SwitchContext context) =>
        context.Settings.SmartTv.IsControllable && context.Settings.PreviousTvSource is not null;

    public async Task<StepResult> ExecuteAsync(SwitchContext context, CancellationToken cancellationToken)
    {
        var control = resolver.Resolve(context.Settings).Source;
        var source = context.Settings.PreviousTvSource!;
        var result = await runner
            .RunAsync(token => control.RestoreAsync(source, token), TimeoutPolicy.TvSourceRestoreAttempts, cancellationToken)
            .ConfigureAwait(false);
        if (result.IsSuccess)
            await store.UpdateAsync(current => current with { PreviousTvSource = null }, cancellationToken).ConfigureAwait(false);

        return result;
    }
}
