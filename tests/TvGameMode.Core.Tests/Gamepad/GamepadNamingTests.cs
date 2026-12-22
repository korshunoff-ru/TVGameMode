using TvGameMode.Core.Gamepad;

namespace TvGameMode.Core.Tests.Gamepad;

public sealed class GamepadNamingTests
{
    private const ushort MicrosoftVendor = 0x045E;
    private const ushort EightBitDoVendor = 0x2DC8;

    [Theory]
    [InlineData("Xbox 360 Controller for Windows", EightBitDoVendor, true)]
    [InlineData("XInput Controller", EightBitDoVendor, true)]
    [InlineData("Xbox 360 Controller for Windows", MicrosoftVendor, false)]
    [InlineData("8BitDo Pro 2", EightBitDoVendor, false)]
    public void Xbox_name_on_a_gamepad_of_another_vendor_is_a_compatibility_name(string name, ushort vendor, bool expected) =>
        GamepadNaming.IsCompatibilityName(Device(name, vendor)).ShouldBe(expected);

    [Fact]
    public void Name_reported_by_the_device_replaces_the_driver_name()
    {
        var device = Device("Xbox 360 Controller for Windows", EightBitDoVendor);

        var named = GamepadNaming.WithReportedName(device, "8BitDo Ultimate 2 Wireless Controller for PC ");

        named.ShouldBe(device with { Name = "8BitDo Ultimate 2 Wireless Controller for PC" });
    }

    [Theory]
    [InlineData(null)]
    [InlineData(" ")]
    [InlineData("Controller")]
    public void Driver_name_stays_when_the_device_reports_nothing_useful(string? reportedName)
    {
        var device = Device("Xbox 360 Controller for Windows", EightBitDoVendor);

        GamepadNaming.WithReportedName(device, reportedName).ShouldBe(device);
    }

    private static GamepadDevice Device(string name, ushort vendor) => new(Guid.Empty, name, vendor, 0x310B);
}
