namespace TvGameMode.Core.Config;

public sealed record ConfigPaths(string Directory)
{
    private const string ConfigFileName = "config.json";
    private const string TempSuffix = ".tmp";
    private const string BackupSuffix = ".bak";
    private const string BrokenMarker = ".broken-";
    private const string BrokenTimestampFormat = "yyyyMMdd-HHmmss";

    public string Config => Path.Combine(Directory, ConfigFileName);

    public string Temp => Config + TempSuffix;

    public string Backup => Config + BackupSuffix;

    public string BrokenAt(DateTimeOffset moment) =>
        Config + BrokenMarker + moment.ToString(BrokenTimestampFormat, System.Globalization.CultureInfo.InvariantCulture);
}
