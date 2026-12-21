using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Tv.Tizen;

public sealed class TizenPower(TizenKeySender keys, TizenTarget target) : ITvPower
{
    public Task<StepResult> TurnOffAsync(CancellationToken cancellationToken) =>
        keys.SendAsync(target, TizenProtocol.PowerKey, FailureKind.TvPowerOffFailed, cancellationToken);
}
