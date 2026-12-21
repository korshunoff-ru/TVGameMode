using TvGameMode.Core.Domain;

namespace TvGameMode.Tv.Network.Discovery.Ssdp;

public static class SsdpTvClassifier
{
    private const string SearchTargetHeader = "ST";
    private const string ServerHeader = "SERVER";

    private static readonly SsdpTvSignature[] Signatures =
    [
        new(SearchTargetHeader, "urn:lge-com:service:webos-second-screen", TvPlatform.Webos),
        new(ServerHeader, "WebOS", TvPlatform.Webos),
        new(ServerHeader, "Chromecast", TvPlatform.Android),
        new(SearchTargetHeader, "urn:samsung.com:device:RemoteControlReceiver", TvPlatform.Tizen),
        new(SearchTargetHeader, "urn:samsung.com:device:MainTVServer2", TvPlatform.Tizen),
    ];

    public static TvPlatform? Classify(SsdpResponse response) =>
        Signatures.FirstOrDefault(signature => signature.Matches(response))?.Platform;
}
