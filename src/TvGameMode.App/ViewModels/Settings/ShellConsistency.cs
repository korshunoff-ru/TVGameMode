using TvGameMode.Core.Settings;

namespace TvGameMode.App.ViewModels.Settings;

public static class ShellConsistency
{
    public static AppSettings Apply(AppSettings settings) =>
        settings with { App = settings.App with { CloseToTray = settings.App.CloseToTray && settings.App.TrayIcon } };
}
