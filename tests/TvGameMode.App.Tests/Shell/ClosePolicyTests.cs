using TvGameMode.App.ViewModels.Shell;
using TvGameMode.Core.Settings;

namespace TvGameMode.App.Tests.Shell;

public sealed class ClosePolicyTests
{
    [Theory]
    [InlineData(true, true, CloseAction.HideToTray)]
    [InlineData(true, false, CloseAction.Exit)]
    [InlineData(false, true, CloseAction.Exit)]
    [InlineData(false, false, CloseAction.Exit)]
    public void Close_hides_to_tray_only_when_tray_icon_and_close_to_tray_are_both_enabled(bool trayIcon, bool closeToTray, CloseAction expected)
    {
        var shell = new ShellSettings { TrayIcon = trayIcon, CloseToTray = closeToTray };

        ClosePolicy.Decide(shell).ShouldBe(expected);
    }
}
