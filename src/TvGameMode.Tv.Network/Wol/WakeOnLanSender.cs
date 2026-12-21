using System.Net;
using System.Net.Sockets;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Tv.Network.Wol;

public sealed class WakeOnLanSender(IUdpSender sender, WakeOnLanTargets targets, TimeProvider time) : IWakeOnLan
{
    private const int PacketCount = 3;
    private const int PacketIntervalMilliseconds = 100;

    private static readonly TimeSpan PacketInterval = TimeSpan.FromMilliseconds(PacketIntervalMilliseconds);

    public async Task<StepResult> SendAsync(MacAddress mac, IpAddressV4 tvIp, CancellationToken cancellationToken)
    {
        var packet = WakeOnLanPacket.Create(mac);
        var destinations = targets.For(tvIp);
        var anyDelivered = false;
        for (var index = 0; index < PacketCount; index++)
        {
            if (index > 0)
                await Task.Delay(PacketInterval, time, cancellationToken).ConfigureAwait(false);

            anyDelivered |= await SendToAllAsync(packet, destinations, cancellationToken).ConfigureAwait(false);
        }

        return anyDelivered
            ? StepResult.Success
            : StepResult.Failed(new StepFailure(FailureKind.WakeOnLanFailed, tvIp.Value));
    }

    private async Task<bool> SendToAllAsync(byte[] packet, IReadOnlyList<IPEndPoint> destinations, CancellationToken cancellationToken)
    {
        var anyDelivered = false;
        foreach (var destination in destinations)
            anyDelivered |= await TrySendAsync(packet, destination, cancellationToken).ConfigureAwait(false);

        return anyDelivered;
    }

    private async Task<bool> TrySendAsync(byte[] packet, IPEndPoint destination, CancellationToken cancellationToken)
    {
        try
        {
            await sender.SendAsync(destination, packet, cancellationToken).ConfigureAwait(false);
            return true;
        }
        catch (SocketException)
        {
            return false;
        }
    }
}
