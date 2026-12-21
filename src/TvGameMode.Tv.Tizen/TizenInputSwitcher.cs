using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Tv.Tizen;

public sealed class TizenInputSwitcher(TizenKeySender keys, ITizenInputCapability capability, TizenTarget target) : ITvInputSwitcher
{
    public async Task<StepResult> SwitchToHdmiAsync(int hdmiInput, CancellationToken cancellationToken)
    {
        if (!await capability.SupportsDirectSelectionAsync(target.Ip, cancellationToken).ConfigureAwait(false))
            return StepResult.Warning(new StepFailure(FailureKind.TvDirectInputUnsupported, target.Ip.Value));

        var key = $"{TizenProtocol.HdmiKeyPrefix}{hdmiInput}";
        return await keys.SendAsync(target, key, FailureKind.TvInputSwitchFailed, cancellationToken).ConfigureAwait(false);
    }
}
