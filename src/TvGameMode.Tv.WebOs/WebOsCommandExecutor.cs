using TvGameMode.Core.Results;

namespace TvGameMode.Tv.WebOs;

public sealed class WebOsCommandExecutor(WebOsSessionOpener opener)
{
    public async Task<StepResult> ExecuteAsync(WebOsTarget target, WebOsCommand command, CancellationToken cancellationToken)
    {
        var opened = await opener.OpenAsync(target, cancellationToken).ConfigureAwait(false);
        if (opened is not { Failure: null, Value: { } session })
            return StepResult.Failed(opened.Failure ?? new StepFailure(FailureKind.Unexpected));

        await using (session.ConfigureAwait(false))
        {
            var reply = await session.RequestAsync(command, cancellationToken).ConfigureAwait(false);
            return ResultOf(reply, command, target);
        }
    }

    private static StepResult ResultOf(WebOsReply reply, WebOsCommand command, WebOsTarget target) =>
        reply switch
        {
            WebOsReply.Succeeded => StepResult.Success,
            WebOsReply.Closed when command.IsDoneWhenTvCloses => StepResult.Success,
            _ => StepResult.Failed(new StepFailure(command.FailureKind, target.Ip.Value)),
        };
}
