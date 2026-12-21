using TvGameMode.Core.Display;

namespace TvGameMode.Sandbox.Commands;

public static class DisplaySnapshotFile
{
    private const string FileName = "tv-game-mode-sandbox-display.snapshot";

    private static readonly string FilePath = Path.Combine(Path.GetTempPath(), FileName);

    public static void Save(DisplaySnapshot snapshot) => File.WriteAllBytes(FilePath, snapshot.Data.ToArray());

    public static bool TryLoad(out DisplaySnapshot snapshot)
    {
        snapshot = null!;
        if (!File.Exists(FilePath))
            return false;

        snapshot = new DisplaySnapshot(File.ReadAllBytes(FilePath));
        return true;
    }
}
