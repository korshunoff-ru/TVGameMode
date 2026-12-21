using System.Net.NetworkInformation;
using TvGameMode.Core.Domain;

namespace TvGameMode.Tv.Network.Arp;

public sealed class IcmpHostPinger : IHostPinger
{
    private const int PingTimeoutMilliseconds = 1000;

    private static readonly TimeSpan PingTimeout = TimeSpan.FromMilliseconds(PingTimeoutMilliseconds);

    public async Task<bool> IsAliveAsync(IpAddressV4 ip, CancellationToken cancellationToken)
    {
        using var ping = new Ping();
        try
        {
            var reply = await ping.SendPingAsync(ip.Value, PingTimeout, cancellationToken: cancellationToken).ConfigureAwait(false);
            return reply.Status == IPStatus.Success;
        }
        catch (PingException)
        {
            return false;
        }
    }
}
