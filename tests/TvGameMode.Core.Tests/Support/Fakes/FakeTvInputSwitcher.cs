using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Core.Tests.Support.Fakes;

public sealed class FakeTvInputSwitcher(CallLog? log = null) : ITvInputSwitcher
{
    public StepResult Result { get; set; } = StepResult.Success;

    public List<int> Switched { get; } = [];

    public Task<StepResult> SwitchToHdmiAsync(int hdmiInput, CancellationToken cancellationToken)
    {
        log?.Record("tv.input");
        Switched.Add(hdmiInput);
        return Task.FromResult(Result);
    }
}
