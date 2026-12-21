using Microsoft.Extensions.Logging;

namespace TvGameMode.Core.Config;

public sealed class ConfigFiles(ConfigPaths paths, TimeProvider time, ILogger<ConfigFiles> logger)
{
    public bool MainExists => File.Exists(paths.Config);

    public Task<string?> ReadMainAsync(CancellationToken cancellationToken) => ReadAsync(paths.Config, cancellationToken);

    public Task<string?> ReadBackupAsync(CancellationToken cancellationToken) => ReadAsync(paths.Backup, cancellationToken);

    public async Task WriteAtomicallyAsync(string text, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(paths.Directory);
        await File.WriteAllTextAsync(paths.Temp, text, cancellationToken).ConfigureAwait(false);
        if (File.Exists(paths.Config))
            File.Replace(paths.Temp, paths.Config, paths.Backup);
        else
            File.Move(paths.Temp, paths.Config);
    }

    public void QuarantineMain()
    {
        var brokenPath = paths.BrokenAt(time.GetUtcNow());
        File.Move(paths.Config, brokenPath, overwrite: true);
        logger.LogWarning("Unreadable config was moved to {BrokenPath}", brokenPath);
    }

    public void RestoreMainFromBackup()
    {
        File.Copy(paths.Backup, paths.Config, overwrite: true);
        logger.LogWarning("Config was restored from backup {BackupPath}", paths.Backup);
    }

    private async Task<string?> ReadAsync(string path, CancellationToken cancellationToken)
    {
        if (!File.Exists(path))
            return null;

        try
        {
            return await File.ReadAllTextAsync(path, cancellationToken).ConfigureAwait(false);
        }
        catch (IOException exception)
        {
            logger.LogWarning(exception, "Config file {Path} could not be read", path);
            return null;
        }
    }
}
