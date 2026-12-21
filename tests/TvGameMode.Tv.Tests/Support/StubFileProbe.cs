using TvGameMode.Core.Ports;

namespace TvGameMode.Tv.Tests.Support;

public sealed class StubFileProbe(bool exists) : IFileProbe
{
    public bool Exists(string path) => exists;
}
