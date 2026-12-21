namespace TvGameMode.Core.Ports;

public interface ITvWebSocket : IAsyncDisposable
{
    Task<bool> TrySendAsync(string message, CancellationToken cancellationToken);

    Task<string?> ReceiveAsync(CancellationToken cancellationToken);
}
