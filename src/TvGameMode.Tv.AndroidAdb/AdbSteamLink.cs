using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Tv.AndroidAdb;

public sealed class AdbSteamLink(AdbConnection connection, AdbDevice device, AdbAppLauncher apps) : ITvSteamLink
{
    private const string Package = "com.valvesoftware.steamlink";
    private const string InstalledMarker = "package:";

    public async Task<Result<bool>> IsInstalledAsync(CancellationToken cancellationToken)
    {
        var found = await connection.ShellAsync(device, ["pm", "path", Package], cancellationToken).ConfigureAwait(false);
        return found.Value is { } output
            ? Result.Ok(output.Text.Contains(InstalledMarker, StringComparison.Ordinal))
            : Result.Fail<bool>(found.Failure ?? new StepFailure(FailureKind.SteamLinkFailed, device.Ip.Value));
    }

    public async Task<StepResult> OpenAsync(CancellationToken cancellationToken)
    {
        var installed = await IsInstalledAsync(cancellationToken).ConfigureAwait(false);
        if (!installed.IsSuccess)
            return StepResult.Failed(installed.Failure);

        return installed.Value
            ? await apps.LaunchAsync(Package, FailureKind.SteamLinkFailed, cancellationToken).ConfigureAwait(false)
            : StepResult.Failed(new StepFailure(FailureKind.SteamLinkMissing, device.Ip.Value));
    }

    public Task<StepResult> ConnectAsync(CancellationToken cancellationToken) =>
        connection.SendKeyAsync(device, AdbKeyPress.Confirm, cancellationToken);

    public async Task<StepResult> CloseAsync(CancellationToken cancellationToken)
    {
        var stopped = await connection.ShellAsync(device, ["am", "force-stop", Package], cancellationToken).ConfigureAwait(false);
        return stopped.IsSuccess
            ? StepResult.Success
            : StepResult.Failed(stopped.Failure ?? new StepFailure(FailureKind.SteamLinkFailed, device.Ip.Value));
    }
}
