using TvGameMode.Core.Ports;

namespace TvGameMode.App.Infrastructure;

public sealed class PhysicalFileProbe : IFileProbe
{
    public bool Exists(string path) => File.Exists(path);
}
