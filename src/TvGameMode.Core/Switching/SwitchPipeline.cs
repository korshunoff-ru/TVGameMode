using Microsoft.Extensions.Logging;

namespace TvGameMode.Core.Switching;

public sealed class SwitchPipeline(SwitchPlanFactory plans, StepGuard guard, TimeProvider time, ILogger<SwitchPipeline> logger)
{
    private const int Idle = 0;
    private const int Running = 1;

    private int _state = Idle;

    public async Task<SwitchResult> RunAsync(SwitchRequest request, IProgress<SwitchProgress>? progress, CancellationToken cancellationToken)
    {
        if (Interlocked.CompareExchange(ref _state, Running, Idle) != Idle)
        {
            logger.LogWarning("Switch to {Mode} rejected: another switch is in progress", request.Target);
            return SwitchResult.Rejected;
        }

        try
        {
            return await RunExclusiveAsync(request, progress, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            Interlocked.Exchange(ref _state, Idle);
        }
    }

    private async Task<SwitchResult> RunExclusiveAsync(SwitchRequest request, IProgress<SwitchProgress>? progress, CancellationToken cancellationToken)
    {
        var context = new SwitchContext(request.Settings, request.Target);
        var run = new SwitchRun(context, plans.StepsFor(context), guard);
        using var limit = new CancellationTokenSource(TimeoutPolicy.GlobalLimit(request.Settings, context.Profile), time);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, limit.Token);
        try
        {
            return Log(request, await run.ExecuteAsync(progress, linked.Token).ConfigureAwait(false));
        }
        catch (OperationCanceledException) when (limit.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
        {
            return Log(request, run.AbortByTimeout());
        }
    }

    private SwitchResult Log(SwitchRequest request, SwitchResult result)
    {
        foreach (var failure in result.Failures)
            logger.LogWarning("Switch to {Mode}: {FailureKind} {Subject}", request.Target, failure.Kind, failure.Subject);

        logger.LogInformation("Switch to {Mode} finished: {Outcome}", request.Target, result.Outcome);
        return result;
    }
}
