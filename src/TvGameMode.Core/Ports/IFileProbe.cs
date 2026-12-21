namespace TvGameMode.Core.Ports;

public interface IFileProbe
{
    bool Exists(string path);
}
