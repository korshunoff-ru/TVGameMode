namespace TvGameMode.Tv.Network.Discovery.Ssdp;

public static class SsdpTvClassifier
{
    private const string ServerHeader = "SERVER";
    private const string AndroidTvMarker = "Chromecast";

    public static bool IsAndroidTv(SsdpResponse response) =>
        response.Header(ServerHeader)?.Contains(AndroidTvMarker, StringComparison.OrdinalIgnoreCase) == true;
}
