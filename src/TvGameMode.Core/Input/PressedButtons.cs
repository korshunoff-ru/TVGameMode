using TvGameMode.Core.Domain;
using TvGameMode.Core.Gamepad;

namespace TvGameMode.Core.Input;

public sealed class PressedButtons
{
    private readonly Dictionary<Guid, GamepadButtons> _byDevice = [];

    public GamepadButtons Merged => _byDevice.Values.Aggregate(GamepadButtons.None, (all, next) => all | next);

    public GamepadButtons Update(GamepadDevice device, GamepadButtons pressed)
    {
        _byDevice.TryGetValue(device.Id, out var previous);
        _byDevice[device.Id] = pressed;
        return pressed & ~previous;
    }

    public void Remove(GamepadDevice device) => _byDevice.Remove(device.Id);
}
