using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Core.Tests.Support.Fakes;

public sealed class FakeTvPower(CallLog? log = null) : ITvPower
{
    public StepResult Result { get; set; } = StepResult.Success;

    public int TurnOffCount { get; private set; }

    public Task<StepResult> TurnOffAsync(CancellationToken cancellationToken)
    {
        log?.Record("tv.off");
        TurnOffCount++;
        return Task.FromResult(Result);
    }
}
