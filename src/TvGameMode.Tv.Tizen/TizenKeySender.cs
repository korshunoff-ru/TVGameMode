using TvGameMode.Core.Results;

namespace TvGameMode.Tv.Tizen;

public sealed class TizenKeySender(TizenChannelOpener opener)
{
    public async Task<StepResult> SendAsync(TizenTarget target, string key, FailureKind failureKind, CancellationToken cancellationToken)
    {
        var opened = await opener.OpenAsync(target, cancellationToken).ConfigureAwait(false);
        if (opened is not { Failure: null, Value: { } channel })
            return StepResult.Failed(opened.Failure ?? new StepFailure(FailureKind.Unexpected));

        await using (channel.ConfigureAwait(false))
        {
            var isSent = await channel.TrySendKeyAsync(key, cancellationToken).ConfigureAwait(false);
            return isSent ? StepResult.Success : StepResult.Failed(new StepFailure(failureKind, target.Ip.Value));
        }
    }
}
