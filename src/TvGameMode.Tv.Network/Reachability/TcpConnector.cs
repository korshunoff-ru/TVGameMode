using System.Net;
using System.Net.Sockets;
using TvGameMode.Core.Tv;

namespace TvGameMode.Tv.Network.Reachability;

public sealed class TcpConnector : ITcpConnector
{
    public async Task<bool> CanConnectAsync(TvEndpoint endpoint, CancellationToken cancellationToken)
    {
        using var client = new TcpClient(AddressFamily.InterNetwork);
        try
        {
            await client.ConnectAsync(IPAddress.Parse(endpoint.Ip.Value), endpoint.ControlPort.Value, cancellationToken).ConfigureAwait(false);
            return true;
        }
        catch (SocketException)
        {
            return false;
        }
    }
}
