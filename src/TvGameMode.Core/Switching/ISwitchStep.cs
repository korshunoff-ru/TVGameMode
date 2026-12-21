using TvGameMode.Core.Results;

namespace TvGameMode.Core.Switching;

public interface ISwitchStep
{
    SwitchStepId Id { get; }

    bool IsCritical { get; }

    bool AppliesTo(SwitchContext context);

    Task<StepResult> ExecuteAsync(SwitchContext context, CancellationToken cancellationToken);
}
