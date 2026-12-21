using Microsoft.Extensions.Logging;
using TvGameMode.App.Infrastructure;

namespace TvGameMode.App.Logging;

public sealed class LogFileService(AppDirectories directories, IFolderOpener folders, ILogger<LogFileService> logger)
{
    private const string FilePattern = "tv_game_mode*.log";

    public void OpenFolder() => folders.Open(directories.Logs);

    public void TruncateCurrent()
    {
        if (!Directory.Exists(directories.Logs))
            return;

        var current = new DirectoryInfo(directories.Logs)
            .GetFiles(FilePattern)
            .OrderByDescending(file => file.LastWriteTimeUtc)
            .FirstOrDefault();
        if (current is null)
            return;

        using var stream = new FileStream(current.FullName, FileMode.Open, FileAccess.Write, FileShare.ReadWrite);
        stream.SetLength(0);
        logger.LogInformation("Log file {FileName} was truncated, archives are kept", current.Name);
    }
}
