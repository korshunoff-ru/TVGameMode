using System.Xml;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Core.Updates;

namespace TvGameMode.Platform.Shell.Updates;

public sealed class GitHubReleaseFeed(UpdateHttpClient http) : IReleaseFeed
{
    private static readonly Uri Address = new("https://github.com/korshunoff-ru/TVGameMode/releases.atom");

    public async Task<Result<IReadOnlyList<Release>>> ListAsync(CancellationToken cancellationToken)
    {
        if (await http.GetTextAsync(Address, cancellationToken).ConfigureAwait(false) is not { } feed)
            return Unavailable();

        try
        {
            return Result.Ok(GitHubReleaseParser.Parse(feed));
        }
        catch (XmlException)
        {
            return Unavailable();
        }
    }

    private static Result<IReadOnlyList<Release>> Unavailable() =>
        Result.Fail<IReadOnlyList<Release>>(new StepFailure(FailureKind.UpdateFeedUnavailable, Address.Host));
}
