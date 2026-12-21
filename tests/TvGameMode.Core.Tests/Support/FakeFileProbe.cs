using TvGameMode.Core.Ports;

namespace TvGameMode.Core.Tests.Support;

public sealed class FakeFileProbe(params string[] existingPaths) : IFileProbe
{
    private readonly List<string> _existing = [.. existingPaths];

    public void Add(string path) => _existing.Add(path);

    public bool Exists(string path) => _existing.Contains(path, StringComparer.OrdinalIgnoreCase);
}
