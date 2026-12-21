using System.IO.Compression;
using TvGameMode.Core.Results;

namespace TvGameMode.Tv.AndroidAdb.PlatformTools;

public sealed class PlatformToolsInstaller(IPackageDownloader downloader, AdbPaths paths)
{
    public async Task<StepResult> InstallAsync(CancellationToken cancellationToken)
    {
        using var archive = new MemoryStream();
        if (!await downloader.DownloadAsync(PlatformToolsSource.DownloadAddress, archive, cancellationToken).ConfigureAwait(false))
            return StepResult.Failed(new StepFailure(FailureKind.AdbNotInstalled, PlatformToolsSource.DownloadHost));

        return Extract(archive);
    }

    private StepResult Extract(MemoryStream archive)
    {
        archive.Position = 0;
        try
        {
            ZipFile.ExtractToDirectory(archive, paths.AdbDirectory, overwriteFiles: true);
            return StepResult.Success;
        }
        catch (Exception exception) when (exception is InvalidDataException or IOException or UnauthorizedAccessException)
        {
            return StepResult.Failed(new StepFailure(FailureKind.AdbNotInstalled, paths.AdbDirectory));
        }
    }
}
