using TvGameMode.Core.Results;

namespace TvGameMode.Core.Switching;

public sealed record SwitchResult(SwitchOutcome Outcome, IReadOnlyList<StepReport> Steps)
{
    public static SwitchResult Rejected { get; } = new(SwitchOutcome.Rejected, []);

    public IEnumerable<StepFailure> Failures => Steps.Select(report => report.Result.Failure).OfType<StepFailure>();
}
