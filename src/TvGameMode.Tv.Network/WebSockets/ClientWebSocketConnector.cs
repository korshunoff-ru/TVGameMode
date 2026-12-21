using System.Net.Http;
using System.Net.WebSockets;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Tv.Network.WebSockets;

public sealed class ClientWebSocketConnector : ITvWebSocketConnector
{
    public async Task<Result<ITvWebSocket>> ConnectAsync(Uri address, CancellationToken cancellationToken)
    {
        var socket = new ClientWebSocket();
        socket.Options.RemoteCertificateValidationCallback = (_, certificate, _, errors) => SelfSignedCertificateTrust.Accepts(certificate, errors);
        try
        {
            await socket.ConnectAsync(address, cancellationToken).ConfigureAwait(false);
            return Result.Ok<ITvWebSocket>(new ClientWebSocketAdapter(socket));
        }
        catch (Exception exception) when (exception is WebSocketException or HttpRequestException)
        {
            socket.Dispose();
            return Result.Fail<ITvWebSocket>(new StepFailure(FailureKind.TvUnreachable, address.Host));
        }
    }
}
