using TvGameMode.App.Resources;
using TvGameMode.Core.Notifications;
using TvGameMode.Core.Results;

namespace TvGameMode.App.ViewModels.Toasts;

public static class NotificationToasts
{
    public static ToastMessage? For(Notification notification) =>
        notification switch
        {
            { Topic: NotificationTopic.TvDidNotRespond } =>
                new(ToastKind.Warning, Strings.ToastTvDidNotRespond, Strings.ToastHdmiSkipped),
            { Topic: NotificationTopic.SteamNotFound } =>
                new(ToastKind.Error, Strings.ToastSteamNotFound, Strings.ToastCheckSteamPath),
            { Topic: NotificationTopic.SwitchFailed, Detail: nameof(FailureKind.SteamLinkMissing) } =>
                new(ToastKind.Error, Strings.ToastSwitchFailed, Strings.ToastSteamLinkMissing),
            _ => null,
        };
}
