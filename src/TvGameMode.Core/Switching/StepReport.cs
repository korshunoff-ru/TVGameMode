using TvGameMode.Core.Results;

namespace TvGameMode.Core.Switching;

public sealed record StepReport(SwitchStepId Step, StepResult Result);
