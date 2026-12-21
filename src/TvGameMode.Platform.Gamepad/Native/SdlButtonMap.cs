using SDL;
using TvGameMode.Core.Domain;

namespace TvGameMode.Platform.Gamepad.Native;

internal static class SdlButtonMap
{
    private const short TriggerPressedThreshold = short.MaxValue / 2;

    public static bool TryMap(SDL_GamepadButton button, out GamepadButtons mapped)
    {
        mapped = button switch
        {
            SDL_GamepadButton.SDL_GAMEPAD_BUTTON_SOUTH => GamepadButtons.A,
            SDL_GamepadButton.SDL_GAMEPAD_BUTTON_EAST => GamepadButtons.B,
            SDL_GamepadButton.SDL_GAMEPAD_BUTTON_WEST => GamepadButtons.X,
            SDL_GamepadButton.SDL_GAMEPAD_BUTTON_NORTH => GamepadButtons.Y,
            SDL_GamepadButton.SDL_GAMEPAD_BUTTON_LEFT_SHOULDER => GamepadButtons.LB,
            SDL_GamepadButton.SDL_GAMEPAD_BUTTON_RIGHT_SHOULDER => GamepadButtons.RB,
            SDL_GamepadButton.SDL_GAMEPAD_BUTTON_BACK => GamepadButtons.Back,
            SDL_GamepadButton.SDL_GAMEPAD_BUTTON_START => GamepadButtons.Start,
            SDL_GamepadButton.SDL_GAMEPAD_BUTTON_GUIDE => GamepadButtons.Guide,
            SDL_GamepadButton.SDL_GAMEPAD_BUTTON_LEFT_STICK => GamepadButtons.LS,
            SDL_GamepadButton.SDL_GAMEPAD_BUTTON_RIGHT_STICK => GamepadButtons.RS,
            SDL_GamepadButton.SDL_GAMEPAD_BUTTON_DPAD_UP => GamepadButtons.DPadUp,
            SDL_GamepadButton.SDL_GAMEPAD_BUTTON_DPAD_DOWN => GamepadButtons.DPadDown,
            SDL_GamepadButton.SDL_GAMEPAD_BUTTON_DPAD_LEFT => GamepadButtons.DPadLeft,
            SDL_GamepadButton.SDL_GAMEPAD_BUTTON_DPAD_RIGHT => GamepadButtons.DPadRight,
            _ => GamepadButtons.None,
        };

        return mapped != GamepadButtons.None;
    }

    public static bool TryMapTrigger(SDL_GamepadAxis axis, out GamepadButtons mapped)
    {
        mapped = axis switch
        {
            SDL_GamepadAxis.SDL_GAMEPAD_AXIS_LEFT_TRIGGER => GamepadButtons.LT,
            SDL_GamepadAxis.SDL_GAMEPAD_AXIS_RIGHT_TRIGGER => GamepadButtons.RT,
            _ => GamepadButtons.None,
        };

        return mapped != GamepadButtons.None;
    }

    public static bool IsTriggerPressed(short axisValue) => axisValue > TriggerPressedThreshold;
}
