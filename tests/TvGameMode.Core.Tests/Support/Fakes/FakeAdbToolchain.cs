using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Core.Tests.Support.Fakes;

public sealed class FakeAdbToolchain : IAdbToolchain
{
    public Uri LicenseAddress { get; } = new("https://example.test/license");

    public bool IsDefaultInstalled { get; set; }

    public HashSet<string> InstalledPaths { get; } = [];

    public StepResult InstallResult { get; set; } = StepResult.Success;

    public int InstallCount { get; private set; }

    public string? DownloadedPath { get; set; }

    public string? FindDownloaded() => IsDefaultInstalled ? DownloadedPath : null;

    public bool IsInstalled(string? customExecutable) =>
        string.IsNullOrWhiteSpace(customExecutable) ? IsDefaultInstalled : InstalledPaths.Contains(customExecutable);

    public Task<StepResult> InstallAsync(CancellationToken cancellationToken)
    {
        InstallCount++;
        IsDefaultInstalled = IsDefaultInstalled || InstallResult.IsSuccess;
        return Task.FromResult(InstallResult);
    }
}
