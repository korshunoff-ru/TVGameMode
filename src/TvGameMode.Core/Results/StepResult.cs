namespace TvGameMode.Core.Results;

public sealed record StepResult(StepStatus Status, StepFailure? Failure = null)
{
    public static StepResult Success { get; } = new(StepStatus.Success);

    public bool IsSuccess => Status == StepStatus.Success;

    public bool IsFailed => Status == StepStatus.Failed;

    public static StepResult Warning(StepFailure failure) => new(StepStatus.Warning, failure);

    public static StepResult Failed(StepFailure failure) => new(StepStatus.Failed, failure);
}
