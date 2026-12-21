using TvGameMode.Core.Gamepad;
using TvGameMode.Core.Ports;

namespace TvGameMode.Core.Input;

public sealed class GamepadSourceFilter(IGamepadService gamepad, ISettingsAccessor settings)
{
    public bool Accepts(GamepadDevice device)
    {
        var selection = settings.Current.App.Gamepad;
        if (!selection.IsAny)
            return device.Id == selection.DeviceId;

        return !device.IsSteamVirtual || gamepad.ListDevices().All(other => other.IsSteamVirtual);
    }
}
