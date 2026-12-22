using System.Text.Json;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Core.Updates;

namespace TvGameMode.Platform.Shell.Updates;

public sealed class GitHubReleaseFeed(UpdateHttpClient http) : IReleaseFeed
{
    private static readonly Uri Address = new("https://api.github.com/repos/korshunoff-ru/TVGameMode/releases?per_page=20");

    public async Task<Result<IReadOnlyList<Release>>> ListAsync(CancellationToken cancellationToken)
    {
        if (await http.GetTextAsync(Address, cancellationToken).ConfigureAwait(false) is not { } json)
            return Unavailable();

        try
        {
            return Result.Ok(GitHubReleaseParser.Parse(json));
        }
        catch (Exception exception) when (exception is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            return Unavailable();
        }
    }

    private static Result<IReadOnlyList<Release>> Unavailable() =>
        Result.Fail<IReadOnlyList<Release>>(new StepFailure(FailureKind.UpdateFeedUnavailable, Address.Host));
}
