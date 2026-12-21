using TvGameMode.App.Hosting;

namespace TvGameMode.App.Tests.Hosting;

public sealed class StartupModeTests
{
    [Fact]
    public void Normal_start_shows_the_window_regardless_of_the_tray()
    {
        StartupModes.For(isMinimizedStart: false, isTrayEnabled: true).ShouldBe(StartupMode.ShowWindow);
        StartupModes.For(isMinimizedStart: false, isTrayEnabled: false).ShouldBe(StartupMode.ShowWindow);
    }

    [Fact]
    public void Minimized_start_with_a_tray_icon_stays_in_the_tray()
    {
        StartupModes.For(isMinimizedStart: true, isTrayEnabled: true).ShouldBe(StartupMode.StayInTray);
    }

    [Fact]
    public void Minimized_start_without_a_tray_icon_goes_to_the_taskbar()
    {
        StartupModes.For(isMinimizedStart: true, isTrayEnabled: false).ShouldBe(StartupMode.ShowMinimized);
    }

    [Theory]
    [InlineData("--minimized", true)]
    [InlineData("--MINIMIZED", true)]
    [InlineData("--gallery", false)]
    public void Minimized_flag_is_read_from_the_command_line(string argument, bool expected)
    {
        StartupModes.IsMinimizedStart([argument]).ShouldBe(expected);
    }

    [Fact]
    public void Missing_flag_means_a_normal_start()
    {
        StartupModes.IsMinimizedStart([]).ShouldBeFalse();
    }
}
