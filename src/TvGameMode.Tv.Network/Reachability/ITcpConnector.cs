using TvGameMode.Core.Tv;

namespace TvGameMode.Tv.Network.Reachability;

public interface ITcpConnector
{
    Task<bool> CanConnectAsync(TvEndpoint endpoint, CancellationToken cancellationToken);
}
