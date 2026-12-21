using Microsoft.Extensions.Logging;
using TvGameMode.Core.Results;

namespace TvGameMode.Core.Switching;

public sealed class StepGuard(ILogger<StepGuard> logger)
{
    public async Task<StepResult> RunAsync(ISwitchStep step, SwitchContext context, CancellationToken cancellationToken)
    {
        try
        {
            var result = await step.ExecuteAsync(context, cancellationToken).ConfigureAwait(false);
            return Normalize(step, result);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "Step {Step} failed unexpectedly", step.Id);
            var failure = new StepFailure(FailureKind.Unexpected, step.Id.ToString());
            return Normalize(step, StepResult.Failed(failure));
        }
    }

    private static StepResult Normalize(ISwitchStep step, StepResult result) =>
        result.IsFailed && !step.IsCritical ? result with { Status = StepStatus.Warning } : result;
}
