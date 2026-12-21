using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Tv.AndroidAdb;

public sealed class AdbInputSwitcher(AdbConnection connection, AdbDevice device) : ITvInputSwitcher
{
    public Task<StepResult> SwitchToHdmiAsync(int hdmiInput, CancellationToken cancellationToken) =>
        connection.SendKeyAsync(device, AdbKeyPress.Hdmi(hdmiInput), cancellationToken);
}
