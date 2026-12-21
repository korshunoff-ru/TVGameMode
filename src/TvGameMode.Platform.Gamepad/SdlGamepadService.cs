using TvGameMode.Core.Gamepad;
using TvGameMode.Core.Ports;
using TvGameMode.Platform.Gamepad.Native;

namespace TvGameMode.Platform.Gamepad;

internal sealed class SdlGamepadService : IGamepadService
{
    private readonly SdlDeviceRegistry _registry;
    private readonly SdlEventLoop _eventLoop;

    public SdlGamepadService(SdlDeviceRegistry registry, SdlEventLoop eventLoop)
    {
        _registry = registry;
        _eventLoop = eventLoop;
        _eventLoop.Start();
    }

    public event EventHandler<GamepadStateChange>? StateChanged
    {
        add => _registry.StateChanged += value;
        remove => _registry.StateChanged -= value;
    }

    public event EventHandler<GamepadDevice>? DeviceConnected
    {
        add => _registry.DeviceConnected += value;
        remove => _registry.DeviceConnected -= value;
    }

    public event EventHandler<GamepadDevice>? DeviceDisconnected
    {
        add => _registry.DeviceDisconnected += value;
        remove => _registry.DeviceDisconnected -= value;
    }

    public IReadOnlyList<GamepadDevice> ListDevices() => _registry.Snapshot();
}
