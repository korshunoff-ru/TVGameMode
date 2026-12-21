using TvGameMode.Core.Domain;
using TvGameMode.Core.Gamepad;
using TvGameMode.Core.Ports;

namespace TvGameMode.Core.Tests.Support.Fakes;

public sealed class FakeGamepadService : IGamepadService
{
    public event EventHandler<GamepadStateChange>? StateChanged;

    public event EventHandler<GamepadDevice>? DeviceConnected;

    public event EventHandler<GamepadDevice>? DeviceDisconnected;

    public List<GamepadDevice> Devices { get; } = [];

    public IReadOnlyList<GamepadDevice> ListDevices() => Devices;

    public void Connect(GamepadDevice device)
    {
        Devices.Add(device);
        DeviceConnected?.Invoke(this, device);
    }

    public void Disconnect(GamepadDevice device)
    {
        Devices.Remove(device);
        DeviceDisconnected?.Invoke(this, device);
    }

    public void Press(GamepadDevice device, GamepadButtons pressed) =>
        StateChanged?.Invoke(this, new GamepadStateChange(device, pressed));
}
