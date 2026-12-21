using TvGameMode.Core.Results;

namespace TvGameMode.Core.Ports;

public interface ITvInputSwitcher
{
    Task<StepResult> SwitchToHdmiAsync(int hdmiInput, CancellationToken cancellationToken);
}
