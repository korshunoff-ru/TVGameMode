using System.Text;
using SDL;
using TvGameMode.Core.Gamepad;

namespace TvGameMode.Platform.Gamepad.Native;

internal static unsafe class SdlDeviceInfo
{
    private const string UnknownName = "Unknown gamepad";
    private const int GuidTextLength = 32;

    public static GamepadDevice Describe(SDL_JoystickID id)
    {
        var device = ReadDevice(id);
        return GamepadNaming.IsCompatibilityName(device)
            ? GamepadNaming.WithReportedName(device, UsbProductName.Find(device))
            : device;
    }

    private static GamepadDevice ReadDevice(SDL_JoystickID id) =>
        new(
            ReadGuid(id),
            SDL3.SDL_GetGamepadNameForID(id) ?? UnknownName,
            SDL3.SDL_GetGamepadVendorForID(id),
            SDL3.SDL_GetGamepadProductForID(id));

    private static Guid ReadGuid(SDL_JoystickID id)
    {
        var buffer = stackalloc byte[GuidTextLength + 1];
        SDL3.SDL_GUIDToString(SDL3.SDL_GetGamepadGUIDForID(id), buffer, GuidTextLength + 1);
        var text = Encoding.ASCII.GetString(buffer, GuidTextLength);
        return Guid.TryParseExact(text, "N", out var guid) ? guid : Guid.Empty;
    }
}
