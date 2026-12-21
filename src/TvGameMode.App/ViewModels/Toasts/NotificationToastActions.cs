using TvGameMode.App.Resources;
using TvGameMode.App.ViewModels.Shell;
using TvGameMode.Core.Notifications;
using TvGameMode.Core.Validation;

namespace TvGameMode.App.ViewModels.Toasts;

public sealed class NotificationToastActions(Lazy<MainWindowViewModel> shell)
{
    public ToastAction? For(NotificationTopic topic) =>
        topic == NotificationTopic.SteamNotFound
            ? new ToastAction(Strings.ToastOpenSettings, () => OpenSettings(SettingsTab.General))
            : null;

    private void OpenSettings(SettingsTab tab)
    {
        shell.Value.ShowWindow();
        shell.Value.OpenSettings(tab);
    }
}
