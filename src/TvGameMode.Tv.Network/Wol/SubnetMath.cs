using System.Net;

namespace TvGameMode.Tv.Network.Wol;

public static class SubnetMath
{
    public static IPAddress? BroadcastIfSameSubnet(IPAddress local, IPAddress mask, IPAddress host)
    {
        var localBytes = local.GetAddressBytes();
        var maskBytes = mask.GetAddressBytes();
        var hostBytes = host.GetAddressBytes();
        var broadcast = new byte[localBytes.Length];
        for (var index = 0; index < broadcast.Length; index++)
        {
            if ((localBytes[index] & maskBytes[index]) != (hostBytes[index] & maskBytes[index]))
                return null;

            broadcast[index] = (byte)(localBytes[index] | ~maskBytes[index]);
        }

        return new IPAddress(broadcast);
    }
}
