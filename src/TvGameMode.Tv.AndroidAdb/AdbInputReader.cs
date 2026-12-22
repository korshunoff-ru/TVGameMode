using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Core.Tv;

namespace TvGameMode.Tv.AndroidAdb;

public sealed class AdbInputReader(AdbTvInputQuery query) : ITvInputReader
{
    public async Task<Result<TvInputSnapshot>> ReadAsync(CancellationToken cancellationToken)
    {
        var inputs = await query.ReadAsync(cancellationToken).ConfigureAwait(false);
        if (inputs.Value is not { } known)
            return Result.Fail<TvInputSnapshot>(inputs.Failure ?? new StepFailure(FailureKind.TvInputSwitchFailed));

        return Result.Ok(new TvInputSnapshot([.. known.HdmiInputIds.Keys.Order()], known.ActiveHdmi()));
    }
}
