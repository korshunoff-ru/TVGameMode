using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Core.Tests.Support.Fakes;

public sealed class FakeTvInputSwitcher(CallLog? log = null) : ITvInputSwitcher
{
    public StepResult Result { get; set; } = StepResult.Success;

    public bool NeverResponds { get; set; }

    public List<int> Switched { get; } = [];

    public async Task<StepResult> SwitchToHdmiAsync(int hdmiInput, CancellationToken cancellationToken)
    {
        log?.Record("tv.input");
        Switched.Add(hdmiInput);
        if (NeverResponds)
            await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);

        return Result;
    }
}
