using TvGameMode.Core.Results;

namespace TvGameMode.Core.Switching;

public sealed class SwitchRun(SwitchContext context, IReadOnlyList<ISwitchStep> steps, StepGuard guard)
{
    private readonly List<StepReport> _reports = [];
    private SwitchStepId? _currentStep;

    public async Task<SwitchResult> ExecuteAsync(IProgress<SwitchProgress>? progress, CancellationToken cancellationToken)
    {
        for (var index = 0; index < steps.Count; index++)
        {
            var step = steps[index];
            _currentStep = step.Id;
            progress?.Report(new SwitchProgress(step.Id, index + 1, steps.Count));
            var result = await guard.RunAsync(step, context, cancellationToken).ConfigureAwait(false);
            _reports.Add(new StepReport(step.Id, result));
            if (result.IsFailed)
                return Build(SwitchOutcome.Failed);
        }

        return Build(_reports.All(report => report.Result.IsSuccess) ? SwitchOutcome.Success : SwitchOutcome.CompletedWithWarnings);
    }

    public SwitchResult AbortByTimeout()
    {
        if (_currentStep is { } step)
            _reports.Add(new StepReport(step, StepResult.Failed(new StepFailure(FailureKind.TimedOut))));

        return Build(context.State.AreDisplaysApplied ? SwitchOutcome.CompletedWithWarnings : SwitchOutcome.Failed);
    }

    private SwitchResult Build(SwitchOutcome outcome) => new(outcome, [.. _reports]);
}
