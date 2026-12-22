using TvGameMode.App.Resources;
using TvGameMode.App.ViewModels.Settings;
using TvGameMode.App.ViewModels.Shell;
using TvGameMode.Core.Notifications;

namespace TvGameMode.App.ViewModels.Toasts;

public sealed class NotificationToastActions(Lazy<MainWindowViewModel> shell)
{
    public ToastAction? For(NotificationTopic topic) =>
        topic == NotificationTopic.SteamNotFound
            ? new ToastAction(Strings.ToastOpenSettings, OpenAppSettings)
            : null;

    private void OpenAppSettings()
    {
        shell.Value.ShowWindow();
        shell.Value.OpenSettings(SettingsPage.App);
    }
}
