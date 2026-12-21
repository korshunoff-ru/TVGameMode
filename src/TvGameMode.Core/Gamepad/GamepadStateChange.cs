using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Gamepad;

public sealed record GamepadStateChange(GamepadDevice Device, GamepadButtons Pressed);
