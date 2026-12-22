using System.IO.Compression;
using TvGameMode.Core.Updates;

namespace TvGameMode.Platform.Shell.Updates;

public sealed class UpdateStager(UpdatePaths paths, InstalledApp installed)
{
    private const string ExecutablePattern = "*.exe";

    public string? Stage()
    {
        if (!installed.CanUpdate)
            return null;

        var version = paths.ReadyVersions().Where(IsNewer).FirstOrDefault();
        var executable = version is null ? null : Extract(version);
        Clean(paths.Ready);
        return executable;
    }

    public void CleanLeftovers()
    {
        Clean(paths.Staging);
        Clean(paths.Backup);
    }

    private bool IsNewer(string version) => ReleaseVersion.Parse(version) is { } parsed && parsed > installed.Version;

    private string? Extract(string version)
    {
        var package = paths.PackageOf(version);
        if (!PackageChecksum.Matches(package, File.ReadAllText(paths.ChecksumOf(version))))
            return null;

        ZipFile.ExtractToDirectory(package, paths.Staging, overwriteFiles: true);
        return Directory.EnumerateFiles(paths.Staging, ExecutablePattern).SingleOrDefault();
    }

    private static void Clean(string directory)
    {
        if (Directory.Exists(directory))
            Directory.Delete(directory, recursive: true);
    }
}
