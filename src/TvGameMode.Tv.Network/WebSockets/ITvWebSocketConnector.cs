using TvGameMode.Core.Results;

namespace TvGameMode.Tv.Network.WebSockets;

public interface ITvWebSocketConnector
{
    Task<Result<ITvWebSocket>> ConnectAsync(Uri address, CancellationToken cancellationToken);
}
