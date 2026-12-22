using TvGameMode.Core.Results;

namespace TvGameMode.Core.Ports;

public interface IAdbToolchain
{
    Uri LicenseAddress { get; }

    string? FindDownloaded();

    bool IsInstalled(string? customExecutable);

    Task<StepResult> InstallAsync(CancellationToken cancellationToken);
}
