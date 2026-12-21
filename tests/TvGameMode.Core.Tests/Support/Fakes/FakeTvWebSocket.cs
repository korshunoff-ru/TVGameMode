using TvGameMode.Core.Ports;

namespace TvGameMode.Core.Tests.Support.Fakes;

public sealed class FakeTvWebSocket : ITvWebSocket
{
    private readonly Queue<string?> _incoming = new();

    public List<string> Sent { get; } = [];

    public bool AcceptsMessages { get; set; } = true;

    public void Enqueue(string? message) => _incoming.Enqueue(message);

    public Task<bool> TrySendAsync(string message, CancellationToken cancellationToken)
    {
        if (AcceptsMessages)
            Sent.Add(message);

        return Task.FromResult(AcceptsMessages);
    }

    public Task<string?> ReceiveAsync(CancellationToken cancellationToken) =>
        Task.FromResult(_incoming.TryDequeue(out var message) ? message : null);

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}
