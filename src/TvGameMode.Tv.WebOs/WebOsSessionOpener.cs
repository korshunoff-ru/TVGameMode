using TvGameMode.Core.Results;
using TvGameMode.Tv.Network.WebSockets;

namespace TvGameMode.Tv.WebOs;

public sealed class WebOsSessionOpener(ITvWebSocketConnector connector)
{
    public async Task<Result<WebOsSession>> OpenAsync(WebOsTarget target, CancellationToken cancellationToken)
    {
        var connected = await connector.ConnectAsync(WebOsProtocol.AddressOf(target.Ip), cancellationToken).ConfigureAwait(false);
        if (connected is not { Failure: null, Value: { } socket })
            return Result.Fail<WebOsSession>(connected.Failure ?? new StepFailure(FailureKind.TvUnreachable, target.Ip.Value));

        var session = new WebOsSession(socket);
        var registration = await session.RegisterAsync(target.ClientKey, cancellationToken).ConfigureAwait(false);
        if (registration.Status == WebOsRegistrationStatus.Registered)
            return Result.Ok(session);

        await session.DisposeAsync().ConfigureAwait(false);
        return Result.Fail<WebOsSession>(FailureFor(registration.Status, target));
    }

    private static StepFailure FailureFor(WebOsRegistrationStatus status, WebOsTarget target) =>
        status switch
        {
            WebOsRegistrationStatus.Closed => new StepFailure(FailureKind.TvUnreachable, target.Ip.Value),
            _ => new StepFailure(FailureKind.PairingKeyInvalid, target.Ip.Value),
        };
}
