using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Tv.AndroidAdb;

public sealed class AdbInputSwitcher(AdbConnection connection, AdbTvInputQuery query, AdbDevice device) : ITvInputSwitcher
{
    private const string ViewAction = "android.intent.action.VIEW";
    private const string PassthroughUriPrefix = "content://android.media.tv/passthrough/";

    public async Task<StepResult> SwitchToHdmiAsync(int hdmiInput, CancellationToken cancellationToken)
    {
        var inputs = await query.ReadAsync(cancellationToken).ConfigureAwait(false);
        if (!inputs.IsSuccess)
            return StepResult.Failed(inputs.Failure);

        var inputId = inputs.Value?.IdOfHdmi(hdmiInput);
        return inputId is null
            ? await connection.SendKeyAsync(device, AdbKeyPress.Hdmi(hdmiInput), cancellationToken).ConfigureAwait(false)
            : await OpenPassthroughAsync(inputId, cancellationToken).ConfigureAwait(false);
    }

    private async Task<StepResult> OpenPassthroughAsync(string inputId, CancellationToken cancellationToken)
    {
        var uri = PassthroughUriPrefix + Uri.EscapeDataString(inputId);
        var result = await connection.ShellAsync(device, ["am", "start", "-a", ViewAction, "-d", uri], cancellationToken).ConfigureAwait(false);
        return AdbConnection.ToStepResult(result, FailureKind.TvInputSwitchFailed, device);
    }
}
