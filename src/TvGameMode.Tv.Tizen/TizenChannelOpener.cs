using TvGameMode.Core.Results;
using TvGameMode.Tv.Network.WebSockets;

namespace TvGameMode.Tv.Tizen;

public sealed class TizenChannelOpener(ITvWebSocketConnector connector)
{
    public async Task<Result<TizenChannel>> OpenAsync(TizenTarget target, CancellationToken cancellationToken)
    {
        if (target.Token is null)
            return Result.Fail<TizenChannel>(new StepFailure(FailureKind.PairingKeyInvalid, target.Ip.Value));

        var connected = await connector.ConnectAsync(TizenProtocol.ChannelAddress(target.Ip, target.Token), cancellationToken).ConfigureAwait(false);
        if (connected is not { Failure: null, Value: { } socket })
            return Result.Fail<TizenChannel>(connected.Failure ?? new StepFailure(FailureKind.TvUnreachable, target.Ip.Value));

        var channel = new TizenChannel(socket);
        var state = await channel.AwaitConnectionAsync(cancellationToken).ConfigureAwait(false);
        if (state.Status == TizenChannelStatus.Connected)
            return Result.Ok(channel);

        await channel.DisposeAsync().ConfigureAwait(false);
        return Result.Fail<TizenChannel>(FailureFor(state.Status, target));
    }

    private static StepFailure FailureFor(TizenChannelStatus status, TizenTarget target) =>
        status == TizenChannelStatus.Closed
            ? new StepFailure(FailureKind.TvUnreachable, target.Ip.Value)
            : new StepFailure(FailureKind.PairingKeyInvalid, target.Ip.Value);
}
