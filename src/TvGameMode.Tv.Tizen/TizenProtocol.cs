using System.Text;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Security;

namespace TvGameMode.Tv.Tizen;

public static class TizenProtocol
{
    public const int ControlPortNumber = 8002;
    public const int InfoPortNumber = 8001;
    public const string ConnectEvent = "ms.channel.connect";
    public const string UnauthorizedEvent = "ms.channel.unauthorized";
    public const string TimeOutEvent = "ms.channel.timeOut";
    public const string PowerKey = "KEY_POWER";
    public const string HdmiKeyPrefix = "KEY_HDMI";

    private const string ApplicationName = "TvGameMode";
    private const string ChannelPath = "/api/v2/channels/samsung.remote.control";

    public static Port ControlPort { get; } = Port.TryCreate(ControlPortNumber, out var port)
        ? port
        : throw new InvalidOperationException("Tizen control port is invalid");

    public static Uri ChannelAddress(IpAddressV4 ip, Secret? token)
    {
        var name = Convert.ToBase64String(Encoding.UTF8.GetBytes(ApplicationName));
        var query = $"name={Uri.EscapeDataString(name)}";
        if (token is { } secret)
            query += $"&token={Uri.EscapeDataString(secret.Value)}";

        return new Uri($"wss://{ip.Value}:{ControlPortNumber}{ChannelPath}?{query}");
    }

    public static Uri DeviceInfoAddress(IpAddressV4 ip) => new($"http://{ip.Value}:{InfoPortNumber}/api/v2/");
}
