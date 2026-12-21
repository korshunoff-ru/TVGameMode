using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Config.Documents;

public sealed record AdbDocument
{
    public int ConnectPort { get; init; } = Defaults.AdbConnectPort.Value;

    public string? Path { get; init; } = Defaults.AdbPath;
}
