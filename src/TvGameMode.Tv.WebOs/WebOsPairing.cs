using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Core.Security;
using TvGameMode.Core.Tv;
using TvGameMode.Tv.Network.WebSockets;

namespace TvGameMode.Tv.WebOs;

public sealed class WebOsPairing(ITvWebSocketConnector connector, TimeProvider time) : ITvPairing
{
    private const int ApprovalTimeoutSeconds = 30;

    private static readonly TimeSpan ApprovalTimeout = TimeSpan.FromSeconds(ApprovalTimeoutSeconds);

    public async Task<Result<PairingGrant>> PairAsync(PairingRequest request, CancellationToken cancellationToken)
    {
        using var timeout = new CancellationTokenSource(ApprovalTimeout, time);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeout.Token);
        try
        {
            return await RegisterAsync(request, linked.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (timeout.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
        {
            return Result.Fail<PairingGrant>(new StepFailure(FailureKind.PairingTimedOut, request.Ip.Value));
        }
    }

    private async Task<Result<PairingGrant>> RegisterAsync(PairingRequest request, CancellationToken cancellationToken)
    {
        var connected = await connector.ConnectAsync(WebOsProtocol.AddressOf(request.Ip), cancellationToken).ConfigureAwait(false);
        if (connected is not { Failure: null, Value: { } socket })
            return Result.Fail<PairingGrant>(connected.Failure ?? new StepFailure(FailureKind.TvUnreachable, request.Ip.Value));

        await using var session = new WebOsSession(socket);
        var registration = await session.RegisterAsync(null, cancellationToken).ConfigureAwait(false);
        if (registration.Status == WebOsRegistrationStatus.PromptShown)
            registration = await session.AwaitApprovalAsync(cancellationToken).ConfigureAwait(false);

        return GrantFrom(registration, request);
    }

    private static Result<PairingGrant> GrantFrom(WebOsRegistration registration, PairingRequest request) =>
        registration is { Status: WebOsRegistrationStatus.Registered, ClientKey: { } clientKey }
            ? Result.Ok(new PairingGrant(new Secret(clientKey)))
            : Result.Fail<PairingGrant>(new StepFailure(FailureKind.PairingRejected, request.Ip.Value));
}
