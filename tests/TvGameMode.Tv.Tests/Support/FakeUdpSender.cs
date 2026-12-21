using System.Net;
using System.Net.Sockets;
using TvGameMode.Tv.Network.Wol;

namespace TvGameMode.Tv.Tests.Support;

public sealed class FakeUdpSender : IUdpSender
{
    public List<(IPEndPoint Target, byte[] Payload)> Sent { get; } = [];

    public bool ShouldFail { get; set; }

    public Task SendAsync(IPEndPoint target, ReadOnlyMemory<byte> payload, CancellationToken cancellationToken)
    {
        if (ShouldFail)
            throw new SocketException((int)SocketError.NetworkUnreachable);

        Sent.Add((target, payload.ToArray()));
        return Task.CompletedTask;
    }
}
