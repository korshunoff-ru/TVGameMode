using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Display;

public sealed record MonitorInfo(
    MonitorId Id,
    string Name,
    string Connector,
    VideoMode NativeMode,
    bool SupportsHdr,
    IReadOnlyList<VideoMode> Modes,
    string? EdidCode = null)
{
    public const string HdmiConnector = "HDMI";
    public const string DviConnector = "DVI";

    public int DiagonalCentimeters { get; init; }
}
