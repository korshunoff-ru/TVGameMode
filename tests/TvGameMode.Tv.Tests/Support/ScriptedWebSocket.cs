using TvGameMode.Tv.Network.WebSockets;

namespace TvGameMode.Tv.Tests.Support;

public sealed class ScriptedWebSocket(params string?[] incoming) : ITvWebSocket
{
    private readonly Queue<string?> _incoming = new(incoming);

    public List<string> Sent { get; } = [];

    public bool IsDisposed { get; private set; }

    public Task<bool> TrySendAsync(string message, CancellationToken cancellationToken)
    {
        Sent.Add(message);
        return Task.FromResult(true);
    }

    public async Task<string?> ReceiveAsync(CancellationToken cancellationToken)
    {
        if (_incoming.TryDequeue(out var message))
            return message;

        await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
        return null;
    }

    public ValueTask DisposeAsync()
    {
        IsDisposed = true;
        return ValueTask.CompletedTask;
    }
}
