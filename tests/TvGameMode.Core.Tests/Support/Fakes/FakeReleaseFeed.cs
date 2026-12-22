using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Core.Updates;

namespace TvGameMode.Core.Tests.Support.Fakes;

public sealed class FakeReleaseFeed : IReleaseFeed
{
    public Result<IReadOnlyList<Release>> Outcome { get; set; } = Result.Ok<IReadOnlyList<Release>>([]);

    public int Requests { get; private set; }

    public void Offer(params string[] versions) =>
        Outcome = Result.Ok<IReadOnlyList<Release>>([.. versions.Select(ReleaseOf)]);

    public Task<Result<IReadOnlyList<Release>>> ListAsync(CancellationToken cancellationToken)
    {
        Requests++;
        return Task.FromResult(Outcome);
    }

    public static Release ReleaseOf(string version) =>
        new(ReleaseVersion.Parse(version)!, new Uri($"https://example.test/{version}.zip"), new Uri($"https://example.test/{version}.zip.sha256"));
}
