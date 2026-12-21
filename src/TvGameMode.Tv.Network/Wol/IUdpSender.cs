using System.Net;

namespace TvGameMode.Tv.Network.Wol;

public interface IUdpSender
{
    Task SendAsync(IPEndPoint target, ReadOnlyMemory<byte> payload, CancellationToken cancellationToken);
}
