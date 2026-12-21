using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Settings;

public sealed record AdbSettings
{
    public Port ConnectPort { get; init; } = Defaults.AdbConnectPort;

    public string? Path { get; init; } = Defaults.AdbPath;
}
