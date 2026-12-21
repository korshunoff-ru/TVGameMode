using TvGameMode.App.Infrastructure;

namespace TvGameMode.App.Tests.Support;

public sealed class FakeFolderOpener : IFolderOpener
{
    public List<string> Opened { get; } = [];

    public void Open(string path) => Opened.Add(path);
}
