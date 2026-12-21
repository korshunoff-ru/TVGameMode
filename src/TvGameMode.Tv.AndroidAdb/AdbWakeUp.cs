using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Tv.AndroidAdb;

public sealed class AdbWakeUp(AdbConnection connection, AdbDevice device) : ITvWakeUp
{
    public Task<StepResult> WakeUpAsync(CancellationToken cancellationToken) =>
        connection.SendKeyAsync(device, AdbKeyPress.WakeUp, cancellationToken);
}
