using TvGameMode.Core.Results;

namespace TvGameMode.Tv.AndroidAdb;

public sealed class AdbTvInputQuery(AdbConnection connection, AdbDevice device)
{
    public async Task<Result<AdbTvInputs>> ReadAsync(CancellationToken cancellationToken)
    {
        var result = await connection.ShellAsync(device, ["dumpsys", "tv_input"], cancellationToken).ConfigureAwait(false);
        return result.Value is { IsSuccess: true } output
            ? Result.Ok(AdbTvInputParser.Parse(output.Text))
            : Result.Fail<AdbTvInputs>(result.Failure ?? new StepFailure(FailureKind.TvInputSwitchFailed, device.Ip.Value));
    }
}
