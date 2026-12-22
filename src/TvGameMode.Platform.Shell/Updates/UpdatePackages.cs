using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Core.Updates;

namespace TvGameMode.Platform.Shell.Updates;

public sealed class UpdatePackages(UpdateHttpClient http, UpdatePaths paths) : IUpdatePackages
{
    public ReleaseVersion? FindReady() => paths.ReadyVersions().Select(ReleaseVersion.Parse).OfType<ReleaseVersion>().Max();

    public async Task<StepResult> DownloadAsync(Release release, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(paths.Root);
        try
        {
            var checksum = await http.GetTextAsync(release.Checksum, cancellationToken).ConfigureAwait(false);
            if (checksum is null || !await SaveAsync(release.Package, cancellationToken).ConfigureAwait(false))
                return StepResult.Failed(new StepFailure(FailureKind.UpdateDownloadFailed, release.Package.Host));

            return Accept(release.Version.ToString(), checksum);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return StepResult.Failed(new StepFailure(FailureKind.UpdateDownloadFailed, exception.Message));
        }
        finally
        {
            File.Delete(paths.Partial);
        }
    }

    private async Task<bool> SaveAsync(Uri package, CancellationToken cancellationToken)
    {
        await using var destination = File.Create(paths.Partial);
        return await http.DownloadAsync(package, destination, cancellationToken).ConfigureAwait(false);
    }

    private StepResult Accept(string version, string checksum)
    {
        if (!PackageChecksum.Matches(paths.Partial, checksum))
            return StepResult.Failed(new StepFailure(FailureKind.UpdateDamaged, version));

        if (Directory.Exists(paths.Ready))
            Directory.Delete(paths.Ready, recursive: true);

        Directory.CreateDirectory(paths.Ready);
        File.WriteAllText(paths.ChecksumOf(version), checksum);
        File.Move(paths.Partial, paths.PackageOf(version));
        return StepResult.Success;
    }
}
