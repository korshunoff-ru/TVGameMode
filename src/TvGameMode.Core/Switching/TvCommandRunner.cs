using TvGameMode.Core.Results;

namespace TvGameMode.Core.Switching;

public sealed class TvCommandRunner(TimeProvider time)
{
    public async Task<StepResult> RunAsync(
        Func<CancellationToken, Task<StepResult>> command,
        int maxAttempts,
        CancellationToken cancellationToken)
    {
        var result = StepResult.Failed(new StepFailure(FailureKind.TimedOut));
        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            result = await AttemptAsync(command, cancellationToken).ConfigureAwait(false);
            if (!result.IsFailed)
                return result;
        }

        return result;
    }

    private async Task<StepResult> AttemptAsync(Func<CancellationToken, Task<StepResult>> command, CancellationToken cancellationToken)
    {
        using var timeout = new CancellationTokenSource(TimeoutPolicy.TvCommand, time);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeout.Token);
        try
        {
            return await command(linked.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (timeout.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
        {
            return StepResult.Failed(new StepFailure(FailureKind.TimedOut));
        }
    }
}
