namespace TvGameMode.Tv.AndroidAdb;

public static class AdbOutputInterpreter
{
    private const string PairedMarker = "Successfully paired";
    private const string ConnectedMarker = "connected to";

    private static readonly string[] UnauthorizedMarkers = ["failed to authenticate", "unauthorized"];

    public static bool IsPaired(string text) => Contains(text, PairedMarker);

    public static AdbConnectOutcome ConnectOutcome(string text) =>
        text switch
        {
            _ when UnauthorizedMarkers.Any(marker => Contains(text, marker)) => AdbConnectOutcome.Unauthorized,
            _ when Contains(text, ConnectedMarker) => AdbConnectOutcome.Connected,
            _ => AdbConnectOutcome.Unreachable,
        };

    private static bool Contains(string text, string marker) => text.Contains(marker, StringComparison.OrdinalIgnoreCase);
}
