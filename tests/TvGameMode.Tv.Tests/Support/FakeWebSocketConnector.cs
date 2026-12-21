using TvGameMode.Core.Results;
using TvGameMode.Tv.Network.WebSockets;

namespace TvGameMode.Tv.Tests.Support;

public sealed class FakeWebSocketConnector(ITvWebSocket? socket) : ITvWebSocketConnector
{
    public List<Uri> Connections { get; } = [];

    public Task<Result<ITvWebSocket>> ConnectAsync(Uri address, CancellationToken cancellationToken)
    {
        Connections.Add(address);
        return Task.FromResult(
            socket is null
                ? Result.Fail<ITvWebSocket>(new StepFailure(FailureKind.TvUnreachable, address.Host))
                : Result.Ok(socket));
    }
}
