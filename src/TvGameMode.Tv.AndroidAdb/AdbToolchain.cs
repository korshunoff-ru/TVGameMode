using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Tv.AndroidAdb.PlatformTools;

namespace TvGameMode.Tv.AndroidAdb;

public sealed class AdbToolchain(PlatformToolsInstaller installer, AdbPaths paths, IFileProbe files) : IAdbToolchain
{
    public Uri LicenseAddress { get; } = new(PlatformToolsSource.LicenseUrl);

    public string? FindDownloaded() => files.Exists(paths.Executable) ? paths.Executable : null;

    public bool IsInstalled(string? customExecutable) =>
        files.Exists(string.IsNullOrWhiteSpace(customExecutable) ? paths.Executable : customExecutable);

    public Task<StepResult> InstallAsync(CancellationToken cancellationToken) => installer.InstallAsync(cancellationToken);
}
