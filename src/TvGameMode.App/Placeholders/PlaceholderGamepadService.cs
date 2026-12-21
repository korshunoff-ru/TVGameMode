using TvGameMode.Core.Gamepad;
using TvGameMode.Core.Ports;

namespace TvGameMode.App.Placeholders;

public sealed class PlaceholderGamepadService : IGamepadService
{
    public event EventHandler<GamepadStateChange>? StateChanged
    {
        add { }
        remove { }
    }

    public event EventHandler<GamepadDevice>? DeviceConnected
    {
        add { }
        remove { }
    }

    public event EventHandler<GamepadDevice>? DeviceDisconnected
    {
        add { }
        remove { }
    }

    public IReadOnlyList<GamepadDevice> ListDevices() => [DemoDevices.Gamepad];
}
