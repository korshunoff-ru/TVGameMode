using TvGameMode.Core.Steam;

namespace TvGameMode.Core.Ports;

public interface ISteamStreamProbe
{
    Task<StreamSnapshot?> ReadAsync(CancellationToken cancellationToken);
}
