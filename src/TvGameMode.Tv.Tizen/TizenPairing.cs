using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Core.Security;
using TvGameMode.Core.Tv;
using TvGameMode.Tv.Network.WebSockets;

namespace TvGameMode.Tv.Tizen;

public sealed class TizenPairing(ITvWebSocketConnector connector, TimeProvider time) : ITvPairing
{
    private const int ApprovalTimeoutSeconds = 30;

    private static readonly TimeSpan ApprovalTimeout = TimeSpan.FromSeconds(ApprovalTimeoutSeconds);

    public async Task<Result<PairingGrant>> PairAsync(PairingRequest request, CancellationToken cancellationToken)
    {
        using var timeout = new CancellationTokenSource(ApprovalTimeout, time);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeout.Token);
        try
        {
            return await RequestTokenAsync(request, linked.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (timeout.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
        {
            return Result.Fail<PairingGrant>(new StepFailure(FailureKind.PairingTimedOut, request.Ip.Value));
        }
    }

    private async Task<Result<PairingGrant>> RequestTokenAsync(PairingRequest request, CancellationToken cancellationToken)
    {
        var connected = await connector.ConnectAsync(TizenProtocol.ChannelAddress(request.Ip, null), cancellationToken).ConfigureAwait(false);
        if (connected is not { Failure: null, Value: { } socket })
            return Result.Fail<PairingGrant>(connected.Failure ?? new StepFailure(FailureKind.TvUnreachable, request.Ip.Value));

        await using var channel = new TizenChannel(socket);
        var state = await channel.AwaitConnectionAsync(cancellationToken).ConfigureAwait(false);
        return GrantFrom(state, request);
    }

    private static Result<PairingGrant> GrantFrom(TizenChannelState state, PairingRequest request) =>
        state switch
        {
            { Status: TizenChannelStatus.Connected, Token: { } token } => Result.Ok(new PairingGrant(new Secret(token))),
            { Status: TizenChannelStatus.TimedOut } => Result.Fail<PairingGrant>(new StepFailure(FailureKind.PairingTimedOut, request.Ip.Value)),
            _ => Result.Fail<PairingGrant>(new StepFailure(FailureKind.PairingRejected, request.Ip.Value)),
        };
}
