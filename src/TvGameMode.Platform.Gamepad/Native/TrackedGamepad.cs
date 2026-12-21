using TvGameMode.Core.Domain;
using TvGameMode.Core.Gamepad;

namespace TvGameMode.Platform.Gamepad.Native;

internal sealed class TrackedGamepad(GamepadDevice device, nint handle)
{
    public GamepadDevice Device { get; } = device;

    public nint Handle { get; } = handle;

    public GamepadButtons Pressed { get; set; }
}
