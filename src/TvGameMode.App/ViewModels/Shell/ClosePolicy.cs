using TvGameMode.Core.Settings;

namespace TvGameMode.App.ViewModels.Shell;

public static class ClosePolicy
{
    public static CloseAction Decide(ShellSettings shell) =>
        shell is { TrayIcon: true, CloseToTray: true } ? CloseAction.HideToTray : CloseAction.Exit;
}
