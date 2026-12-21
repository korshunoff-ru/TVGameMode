using TvGameMode.Core.Gamepad;

namespace TvGameMode.Core.Ports;

public interface IGamepadService
{
    event EventHandler<GamepadStateChange>? StateChanged;

    event EventHandler<GamepadDevice>? DeviceConnected;

    event EventHandler<GamepadDevice>? DeviceDisconnected;

    IReadOnlyList<GamepadDevice> ListDevices();
}
