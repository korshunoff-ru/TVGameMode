using TvGameMode.Core.Ports;

namespace TvGameMode.Core.Tests.Support;

public sealed class FakeFileProbe(params string[] existingPaths) : IFileProbe
{
    public bool Exists(string path) => existingPaths.Contains(path, StringComparer.OrdinalIgnoreCase);
}
