namespace TvGameMode.Tv.AndroidAdb;

public sealed record AdbPaths(string DataDirectory)
{
    private const string AdbDirectoryName = "adb";
    private const string PlatformToolsDirectoryName = "platform-tools";
    private const string ExecutableName = "adb.exe";

    public string AdbDirectory => Path.Combine(DataDirectory, AdbDirectoryName);

    public string KeysDirectory => AdbDirectory;

    public string Executable => Path.Combine(AdbDirectory, PlatformToolsDirectoryName, ExecutableName);
}
