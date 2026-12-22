using TvGameMode.Core.Domain;
using TvGameMode.Core.Results;
using TvGameMode.Tv.AndroidAdb.Process;

namespace TvGameMode.Tv.AndroidAdb;

public sealed class AdbConnection(AdbCommandRunner runner)
{
    public async Task<StepResult> PairAsync(AdbDevice pairingEndpoint, PairingCode code, CancellationToken cancellationToken)
    {
        var arguments = new List<ProcessArgument> { "pair", pairingEndpoint.Address, new ProcessArgument(code.Digits, IsSecret: true) };
        var result = await runner.RunAsync(arguments, pairingEndpoint.Executable, cancellationToken).ConfigureAwait(false);
        return result.Value is { } output && AdbOutputInterpreter.IsPaired(output.Text)
            ? StepResult.Success
            : StepResult.Failed(result.Failure ?? new StepFailure(FailureKind.AdbPairingFailed, pairingEndpoint.Ip.Value));
    }

    public async Task<StepResult> ConnectAsync(AdbDevice device, CancellationToken cancellationToken)
    {
        var result = await runner.RunAsync(["connect", device.Address], device.Executable, cancellationToken).ConfigureAwait(false);
        if (result.Value is not { } output)
            return StepResult.Failed(result.Failure ?? new StepFailure(FailureKind.Unexpected));

        return AdbOutputInterpreter.ConnectOutcome(output.Text) switch
        {
            AdbConnectOutcome.Connected => StepResult.Success,
            AdbConnectOutcome.Unauthorized => StepResult.Failed(new StepFailure(FailureKind.AdbPairingFailed, device.Ip.Value)),
            _ => StepResult.Failed(new StepFailure(FailureKind.TvUnreachable, device.Ip.Value)),
        };
    }

    public async Task<StepResult> SendKeyAsync(AdbDevice device, AdbKeyPress key, CancellationToken cancellationToken)
    {
        var result = await ShellAsync(device, ["input", "keyevent", key.KeyCode], cancellationToken).ConfigureAwait(false);
        return ToStepResult(result, key.FailureKind, device);
    }

    public async Task<Result<ProcessOutput>> ShellAsync(AdbDevice device, IReadOnlyList<ProcessArgument> command, CancellationToken cancellationToken)
    {
        var connected = await ConnectAsync(device, cancellationToken).ConfigureAwait(false);
        if (connected.IsFailed)
            return Result.Fail<ProcessOutput>(connected.Failure ?? new StepFailure(FailureKind.TvUnreachable, device.Ip.Value));

        List<ProcessArgument> arguments = ["-s", device.Address, "shell", .. command];
        return await runner.RunAsync(arguments, device.Executable, cancellationToken).ConfigureAwait(false);
    }

    public static StepResult ToStepResult(Result<ProcessOutput> result, FailureKind failureKind, AdbDevice device) =>
        result.Value is { IsSuccess: true }
            ? StepResult.Success
            : StepResult.Failed(result.Failure ?? new StepFailure(failureKind, device.Ip.Value));
}
