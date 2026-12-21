namespace TvGameMode.Tv.AndroidAdb.PlatformTools;

public static class PlatformToolsSource
{
    public const string DownloadHost = "dl.google.com";
    public const string LicenseUrl = "https://developer.android.com/studio/releases/platform-tools";

    public static Uri DownloadAddress { get; } = new($"https://{DownloadHost}/android/repository/platform-tools-latest-windows.zip");
}
