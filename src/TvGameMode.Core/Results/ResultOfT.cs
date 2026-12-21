using System.Diagnostics.CodeAnalysis;

namespace TvGameMode.Core.Results;

public readonly record struct Result<T>(T? Value, StepFailure? Failure)
{
    [MemberNotNullWhen(false, nameof(Failure))]
    public bool IsSuccess => Failure is null;
}
