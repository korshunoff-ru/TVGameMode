using TvGameMode.Core.Config.Documents;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Config.Mappers;

internal static class SmartTvMapper
{
    public static SmartTvSettings Read(SmartTvDocument? document)
    {
        if (document is null)
            return new SmartTvSettings();

        return new SmartTvSettings
        {
            IsEnabled = document.Enabled,
            Name = document.Name,
            Ip = IpAddressV4.TryCreate(document.Ip, out var ip) ? ip : null,
            Mac = MacAddress.TryCreate(document.Mac, out var mac) ? mac : null,
            Uuid = document.Uuid,
            WakeOnLan = document.Wol,
            BootWait = DurationMapper.Read(document.BootWaitSec, Defaults.BootWait),
            HdmiInput = document.HdmiInput,
            TurnOffOnPc = document.TurnOffOnPc,
            UseSteamLink = document.SteamLink,
            TurnOffPcMonitor = document.TurnOffPcMonitor,
            Adb = ReadAdb(document.Adb),
        };
    }

    public static SmartTvDocument Write(SmartTvSettings settings) =>
        new()
        {
            Enabled = settings.IsEnabled,
            Name = settings.Name,
            Ip = settings.Ip?.Value,
            Mac = settings.Mac?.Value,
            Uuid = settings.Uuid,
            Wol = settings.WakeOnLan,
            BootWaitSec = DurationMapper.Write(settings.BootWait),
            HdmiInput = settings.HdmiInput,
            TurnOffOnPc = settings.TurnOffOnPc,
            SteamLink = settings.UseSteamLink,
            TurnOffPcMonitor = settings.TurnOffPcMonitor,
            Adb = new AdbDocument { ConnectPort = settings.Adb.ConnectPort.Value, Path = settings.Adb.Path },
        };

    private static AdbSettings ReadAdb(AdbDocument? document) =>
        new()
        {
            ConnectPort = document is not null && Port.TryCreate(document.ConnectPort, out var port) ? port : Defaults.AdbConnectPort,
            Path = string.IsNullOrWhiteSpace(document?.Path) ? Defaults.AdbPath : document.Path,
        };
}
