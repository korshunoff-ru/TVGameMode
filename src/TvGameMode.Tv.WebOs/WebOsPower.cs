using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Tv.WebOs;

public sealed class WebOsPower(WebOsCommandExecutor executor, WebOsTarget target) : ITvPower
{
    public Task<StepResult> TurnOffAsync(CancellationToken cancellationToken)
    {
        var command = new WebOsCommand(WebOsProtocol.TurnOffUri, null, FailureKind.TvPowerOffFailed, IsDoneWhenTvCloses: true);
        return executor.ExecuteAsync(target, command, cancellationToken);
    }
}
