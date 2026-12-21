using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Tv.AndroidAdb;

public sealed class AdbPower(AdbConnection connection, AdbDevice device) : ITvPower
{
    public Task<StepResult> TurnOffAsync(CancellationToken cancellationToken) =>
        connection.SendKeyAsync(device, AdbKeyPress.Sleep, cancellationToken);

    public Task<StepResult> WakeUpAsync(CancellationToken cancellationToken) =>
        connection.SendKeyAsync(device, AdbKeyPress.WakeUp, cancellationToken);
}
