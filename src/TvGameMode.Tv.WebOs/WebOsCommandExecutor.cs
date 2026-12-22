using TvGameMode.Core.Results;

namespace TvGameMode.Tv.WebOs;

public sealed class WebOsCommandExecutor(WebOsSessionOpener opener)
{
    public async Task<StepResult> ExecuteAsync(WebOsTarget target, WebOsCommand command, CancellationToken cancellationToken)
    {
        var response = await QueryAsync(target, command, cancellationToken).ConfigureAwait(false);
        return response.IsSuccess ? StepResult.Success : StepResult.Failed(response.Failure);
    }

    public async Task<Result<WebOsResponse>> QueryAsync(WebOsTarget target, WebOsCommand command, CancellationToken cancellationToken)
    {
        var opened = await opener.OpenAsync(target, cancellationToken).ConfigureAwait(false);
        if (opened is not { Failure: null, Value: { } session })
            return Result.Fail<WebOsResponse>(opened.Failure ?? new StepFailure(FailureKind.Unexpected));

        await using (session.ConfigureAwait(false))
        {
            var response = await session.RequestAsync(command, cancellationToken).ConfigureAwait(false);
            return IsAccepted(response.Reply, command)
                ? Result.Ok(response)
                : Result.Fail<WebOsResponse>(new StepFailure(command.FailureKind, target.Ip.Value));
        }
    }

    private static bool IsAccepted(WebOsReply reply, WebOsCommand command) =>
        reply == WebOsReply.Succeeded || (reply == WebOsReply.Closed && command.IsDoneWhenTvCloses);
}
