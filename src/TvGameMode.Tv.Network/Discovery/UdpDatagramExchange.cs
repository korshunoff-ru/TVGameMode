using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Threading.Channels;
using TvGameMode.Core.Domain;

namespace TvGameMode.Tv.Network.Discovery;

public sealed class UdpDatagramExchange(TimeProvider time) : IDatagramExchange
{
    public async IAsyncEnumerable<Datagram> ExchangeAsync(
        DatagramProbe probe,
        TimeSpan window,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var channel = Channel.CreateUnbounded<Datagram>();
        using var windowEnd = new CancellationTokenSource(window, time);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, windowEnd.Token);
        var pumps = LocalIpv4Addresses.List().Select(address => PumpAsync(address, probe, channel.Writer, linked.Token));
        var completion = Task.WhenAll(pumps).ContinueWith(_ => channel.Writer.TryComplete(), TaskScheduler.Default);
        try
        {
            await foreach (var datagram in channel.Reader.ReadAllAsync(CancellationToken.None).ConfigureAwait(false))
                yield return datagram;
        }
        finally
        {
            await linked.CancelAsync().ConfigureAwait(false);
            await completion.ConfigureAwait(false);
        }

        cancellationToken.ThrowIfCancellationRequested();
    }

    private static async Task PumpAsync(IPAddress local, DatagramProbe probe, ChannelWriter<Datagram> writer, CancellationToken cancellationToken)
    {
        try
        {
            using var client = new UdpClient(new IPEndPoint(local, 0));
            client.Client.SetSocketOption(SocketOptionLevel.IP, SocketOptionName.MulticastInterface, local.GetAddressBytes());
            await client.SendAsync(probe.Payload, probe.Target, cancellationToken).ConfigureAwait(false);
            while (await TryReceiveAsync(client, cancellationToken).ConfigureAwait(false) is { } datagram)
                writer.TryWrite(datagram);
        }
        catch (Exception exception) when (exception is SocketException or OperationCanceledException)
        {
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
