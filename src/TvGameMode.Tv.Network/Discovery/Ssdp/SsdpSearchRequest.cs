using System.Net;
using System.Text;

namespace TvGameMode.Tv.Network.Discovery.Ssdp;

public static class SsdpSearchRequest
{
    private const string MulticastAddress = "239.255.255.250";
    private const int MulticastPort = 1900;
    private const int MaxWaitSeconds = 2;
    private const string LineBreak = "\r\n";

    public static DatagramProbe Create()
    {
        var lines = new[]
        {
            "M-SEARCH * HTTP/1.1",
            $"HOST: {MulticastAddress}:{MulticastPort}",
            "MAN: \"ssdp:discover\"",
            $"MX: {MaxWaitSeconds}",
            "ST: ssdp:all",
            string.Empty,
            string.Empty,
        };
        var payload = Encoding.ASCII.GetBytes(string.Join(LineBreak, lines));
        return new DatagramProbe(new IPEndPoint(IPAddress.Parse(MulticastAddress), MulticastPort), payload);
    }
}
