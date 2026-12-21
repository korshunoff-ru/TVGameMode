using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Tv;

namespace TvGameMode.Tv.AndroidAdb;

public sealed class AdbControllerFactory(AdbConnection adb, TimeProvider time) : IPlatformControllerFactory
{
    public TvPlatform Platform => TvPlatform.Android;

    public ITvController Create(TvConnection connection)
    {
        var settings = connection.Settings;
        var ip = settings.Ip ?? throw new InvalidOperationException("Smart TV address is not set");
        var connectPort = settings.Adb.ConnectPort;
        var device = new AdbDevice(ip, connectPort, settings.Adb.Path);
        return new TvController(
            connectPort,
            new AdbInputSwitcher(adb, device),
            new AdbPower(adb, device),
            new AdbWakeUp(adb, device),
            new AdbPairing(adb, device, time));
    }
}
