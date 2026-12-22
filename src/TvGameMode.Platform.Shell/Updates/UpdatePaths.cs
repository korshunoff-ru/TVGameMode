namespace TvGameMode.Platform.Shell.Updates;

public sealed record UpdatePaths(string Root)
{
    private const string StagingFolder = "staging";
    private const string BackupFolder = "backup";
    private const string ReadyFolder = "ready";
    private const string PackageExtension = ".zip";
    private const string ChecksumExtension = ".zip.sha256";
    private const string PartialName = "download.partial";

    public string Staging => Path.Combine(Root, StagingFolder);

    public string Backup => Path.Combine(Root, BackupFolder);

    public string Ready => Path.Combine(Root, ReadyFolder);

    public string Partial => Path.Combine(Root, PartialName);

    public string PackageOf(string version) => Path.Combine(Ready, version + PackageExtension);

    public string ChecksumOf(string version) => Path.Combine(Ready, version + ChecksumExtension);

    public IEnumerable<string> ReadyVersions() =>
        Directory.Exists(Ready)
            ? Directory.EnumerateFiles(Ready, $"*{PackageExtension}").Select(Path.GetFileNameWithoutExtension).OfType<string>()
            : [];
}
