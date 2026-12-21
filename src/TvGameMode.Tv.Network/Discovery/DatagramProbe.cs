using System.Net;

namespace TvGameMode.Tv.Network.Discovery;

public sealed record DatagramProbe(IPEndPoint Target, byte[] Payload);
