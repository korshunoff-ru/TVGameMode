namespace TvGameMode.Platform.Shell.Updates;

public sealed class UpdateInstaller(UpdatePaths paths)
{
    public void Install(string stagedExecutable, string targetExecutable)
    {
        var files = Plan(stagedExecutable, targetExecutable);
        BackUp(files);
        try
        {
            foreach (var file in files)
                CopyOver(file.Source, file.Target);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            Restore(files);
            throw;
        }
    }

    private List<UpdateFile> Plan(string stagedExecutable, string targetExecutable)
    {
        var source = Path.GetDirectoryName(stagedExecutable)!;
        var target = Path.GetDirectoryName(targetExecutable)!;
        return
        [
            .. Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories)
                .Select(file => file == stagedExecutable
                    ? new UpdateFile(file, targetExecutable, Path.Combine(paths.Backup, Path.GetFileName(targetExecutable)))
                    : FileOf(file, Path.GetRelativePath(source, file), target)),
        ];
    }

    private UpdateFile FileOf(string source, string relativePath, string targetDirectory) =>
        new(source, Path.Combine(targetDirectory, relativePath), Path.Combine(paths.Backup, relativePath));

    private static void BackUp(List<UpdateFile> files)
    {
        foreach (var file in files.Where(file => File.Exists(file.Target)))
            CopyOver(file.Target, file.Backup);
    }

    private static void Restore(List<UpdateFile> files)
    {
        foreach (var file in files)
        {
            if (File.Exists(file.Backup))
                CopyOver(file.Backup, file.Target);
            else
                File.Delete(file.Target);
        }
    }

    private static void CopyOver(string source, string target)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        File.Copy(source, target, overwrite: true);
    }
}
