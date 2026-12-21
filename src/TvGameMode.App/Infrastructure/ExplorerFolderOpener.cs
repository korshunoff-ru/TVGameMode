using System.Diagnostics;

namespace TvGameMode.App.Infrastructure;

public sealed class ExplorerFolderOpener : IFolderOpener
{
    public void Open(string path)
    {
        Directory.CreateDirectory(path);
        using var process = Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
    }
}
