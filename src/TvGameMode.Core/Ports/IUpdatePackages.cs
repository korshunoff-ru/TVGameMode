using TvGameMode.Core.Results;
using TvGameMode.Core.Updates;

namespace TvGameMode.Core.Ports;

public interface IUpdatePackages
{
    ReleaseVersion? FindReady();

    Task<StepResult> DownloadAsync(Release release, CancellationToken cancellationToken);
}
