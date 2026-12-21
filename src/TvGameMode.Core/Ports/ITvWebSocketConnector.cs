using TvGameMode.Core.Results;

namespace TvGameMode.Core.Ports;

public interface ITvWebSocketConnector
{
    Task<Result<ITvWebSocket>> ConnectAsync(Uri address, CancellationToken cancellationToken);
}
