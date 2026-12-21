using TvGameMode.Core.Display;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Core.Switching.Steps;

public sealed class ApplyDisplaysStep(IDisplayService displays) : ISwitchStep
{
    public SwitchStepId Id => SwitchStepId.ApplyDisplays;

    public bool IsCritical => true;

    public bool AppliesTo(SwitchContext context) => true;

    public async Task<StepResult> ExecuteAsync(SwitchContext context, CancellationToken cancellationToken)
    {
        if (!DisplayConfigurationFactory.TryCreate(context.Settings, context.Target, out var configuration))
            return StepResult.Failed(new StepFailure(FailureKind.DisplayNotFound));

        var missing = MonitorAvailability.FindMissing(context.Settings.Displays, context.Profile.Topology, displays.ListMonitors());
        if (missing is not null)
            return StepResult.Failed(new StepFailure(FailureKind.DisplayNotFound, missing.Name));

        var snapshot = displays.CaptureSnapshot();
        if (!snapshot.IsSuccess)
            return StepResult.Failed(snapshot.Failure);

        context.State.DisplaySnapshot = snapshot.Value;
        return await ApplyWithRollbackAsync(context, configuration, cancellationToken).ConfigureAwait(false);
    }

    private async Task<StepResult> ApplyWithRollbackAsync(SwitchContext context, DisplayConfiguration configuration, CancellationToken cancellationToken)
    {
        var snapshot = context.State.DisplaySnapshot!;
        try
        {
            var result = await displays.ApplyAsync(configuration, cancellationToken).ConfigureAwait(false);
            if (result.IsFailed)
                await displays.RestoreAsync(snapshot, cancellationToken).ConfigureAwait(false);

            context.State.AreDisplaysApplied = !result.IsFailed;
            return result;
        }
        catch (OperationCanceledException)
        {
            await displays.RestoreAsync(snapshot, CancellationToken.None).ConfigureAwait(false);
            throw;
        }
    }
}
