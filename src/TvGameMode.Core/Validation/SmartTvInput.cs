namespace TvGameMode.Core.Validation;

public sealed record SmartTvInput
{
    public string? Ip { get; init; }

    public string? Mac { get; init; }

    public string? AdbConnectPort { get; init; }

    public string? AdbPairPort { get; init; }

    public string? AdbPairingCode { get; init; }
}
