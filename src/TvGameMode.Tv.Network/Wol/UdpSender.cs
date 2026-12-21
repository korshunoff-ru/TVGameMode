using System.Net;
using System.Net.Sockets;

namespace TvGameMode.Tv.Network.Wol;

public sealed class UdpSender : IUdpSender
{
    public async Task SendAsync(IPEndPoint target, ReadOnlyMemory<byte> payload, CancellationToken cancellationToken)
    {
        using var client = new UdpClient(AddressFamily.InterNetwork) { EnableBroadcast = true };
        await client.SendAsync(payload, target, cancellationToken).ConfigureAwait(false);
    }
}
