using TvGameMode.Core.Domain;

namespace TvGameMode.Tv.WebOs;

public static class WebOsProtocol
{
    public const int ControlPortNumber = 3001;
    public const string RegisterId = "register_0";
    public const string RequestIdPrefix = "cmd_";
    public const string SwitchInputUri = "ssap://tv/switchInput";
    public const string TurnOffUri = "ssap://system/turnOff";
    public const string ForegroundAppUri = "ssap://com.webos.applicationManager/getForegroundAppInfo";
    public const string LaunchUri = "ssap://system.launcher/launch";
    public const string HdmiInputPrefix = "HDMI_";
    public const string RegisterType = "register";
    public const string RequestType = "request";
    public const string RegisteredType = "registered";
    public const string ResponseType = "response";
    public const string ErrorType = "error";

    public static Port ControlPort { get; } = Port.TryCreate(ControlPortNumber, out var port)
        ? port
        : throw new InvalidOperationException("webOS control port is invalid");

    public static Uri AddressOf(IpAddressV4 ip) => new($"wss://{ip.Value}:{ControlPortNumber}");
}
