namespace TvGameMode.Core.Gamepad;

public static class GamepadNaming
{
    private const ushort MicrosoftVendorId = 0x045E;
    private const string GenericReportedName = "Controller";
    private static readonly string[] CompatibilityMarkers = ["Xbox", "XInput"];

    public static bool IsCompatibilityName(GamepadDevice device) =>
        device.VendorId != MicrosoftVendorId
        && CompatibilityMarkers.Any(marker => device.Name.Contains(marker, StringComparison.OrdinalIgnoreCase));

    public static GamepadDevice WithReportedName(GamepadDevice device, string? reportedName)
    {
        var name = reportedName?.Trim();
        return string.IsNullOrEmpty(name) || name.Equals(GenericReportedName, StringComparison.OrdinalIgnoreCase)
            ? device
            : device with { Name = name };
    }
}
