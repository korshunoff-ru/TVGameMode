using TvGameMode.Core.Results;

namespace TvGameMode.Core.Ports;

public interface IAdbToolchain
{
    Uri LicenseAddress { get; }

    bool IsInstalled(string? customExecutable);

    Task<StepResult> InstallAsync(CancellationToken cancellationToken);
}
