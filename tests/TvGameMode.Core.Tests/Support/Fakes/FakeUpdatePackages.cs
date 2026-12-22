using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Core.Updates;

namespace TvGameMode.Core.Tests.Support.Fakes;

public sealed class FakeUpdatePackages : IUpdatePackages
{
    public StepResult Result { get; set; } = StepResult.Success;

    public ReleaseVersion? Ready { get; set; }

    public List<Release> Downloaded { get; } = [];

    public ReleaseVersion? FindReady() => Ready;

    public Task<StepResult> DownloadAsync(Release release, CancellationToken cancellationToken)
    {
        Downloaded.Add(release);
        return Task.FromResult(Result);
    }
}
