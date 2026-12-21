using System.Net.Sockets;
using System.Runtime.CompilerServices;
using TvGameMode.Core.Domain;

namespace TvGameMode.Tv.Network.Discovery;

public sealed class UdpDatagramExchange(TimeProvider time) : IDatagramExchange
{
    public async IAsyncEnumerable<Datagram> ExchangeAsync(
        DatagramProbe probe,
        TimeSpan window,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        using var client = new UdpClient(AddressFamily.InterNetwork);
        using var windowEnd = new CancellationTokenSource(window, time);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, windowEnd.Token);
        if (!await TrySendAsync(client, probe, linked.Token).ConfigureAwait(false))
            yield break;

        while (await TryReceiveAsync(client, linked.Token).ConfigureAwait(false) is { } datagram)
            yield return datagram;

        cancellationToken.ThrowIfCancellationRequested();
    }

    private static async Task<bool> TrySendAsync(UdpClient client, DatagramProbe probe, CancellationToken cancellationToken)
    {
        try
        {
            await client.SendAsync(probe.Payload, probe.Target, cancellationToken).ConfigureAwait(false);
            return true;
        }
        catch (SocketException)
        {
            return false;
        }
    }

    private static async Task<Datagram?> TryReceiveAsync(UdpClient client, CancellationToken cancellationToken)
    {
        try
        {
            var received = await client.ReceiveAsync(cancellationToken).ConfigureAwait(false);
            return IpAddressV4.TryCreate(received.RemoteEndPoint.Address.ToString(), out var source)
                ? new Datagram(source, received.Buffer)
                : null;
        }
        catch (Exception exception) when (exception is OperationCanceledException or SocketException)
        {
            return null;
        }
    }
}
