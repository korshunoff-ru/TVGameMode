namespace TvGameMode.Tv.Network.WebSockets;

public interface ITvWebSocket : IAsyncDisposable
{
    Task<bool> TrySendAsync(string message, CancellationToken cancellationToken);

    Task<string?> ReceiveAsync(CancellationToken cancellationToken);
}
