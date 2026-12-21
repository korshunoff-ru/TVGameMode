using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Core.Tests.Support.Fakes;

public sealed class FakeTvWebSocketConnector(FakeTvWebSocket socket) : ITvWebSocketConnector
{
    public StepFailure? Failure { get; set; }

    public List<Uri> Connected { get; } = [];

    public Task<Result<ITvWebSocket>> ConnectAsync(Uri address, CancellationToken cancellationToken)
    {
        Connected.Add(address);
        return Task.FromResult(Failure is null ? Result.Ok<ITvWebSocket>(socket) : Result.Fail<ITvWebSocket>(Failure));
    }
}
