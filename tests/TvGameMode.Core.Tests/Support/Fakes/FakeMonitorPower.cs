using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Core.Tests.Support.Fakes;

public sealed class FakeMonitorPower(CallLog? log = null) : IMonitorPower
{
    public Task<StepResult> TurnOffAsync(CancellationToken cancellationToken)
    {
        log?.Record("monitor.off");
        return Task.FromResult(StepResult.Success);
    }

    public Task<StepResult> TurnOnAsync(CancellationToken cancellationToken)
    {
        log?.Record("monitor.on");
        return Task.FromResult(StepResult.Success);
    }
}
