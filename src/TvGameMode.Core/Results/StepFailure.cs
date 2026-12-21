namespace TvGameMode.Core.Results;

public sealed record StepFailure(FailureKind Kind, string? Subject = null);
