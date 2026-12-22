using TvGameMode.App.Resources;
using TvGameMode.App.ViewModels.Dashboard;
using TvGameMode.Core.Notifications;
using TvGameMode.Core.Results;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Validation;

namespace TvGameMode.App.ViewModels.Toasts;

public static class NotificationToasts
{
    public static ToastMessage For(Notification notification, AppSettings settings) =>
        notification.Topic switch
        {
            NotificationTopic.SwitchedToPc => new(Kind(notification), Strings.ToastSwitchedToPc),
            NotificationTopic.SwitchedToTv => new(Kind(notification), Strings.ToastSwitchedToTv),
            NotificationTopic.SwitchedWithWarnings => new(Kind(notification), Strings.ToastSwitchedWithWarnings, Strings.ToastSeeLogs),
            NotificationTopic.SwitchFailed => new(Kind(notification), Strings.ToastSwitchFailed, FailureText(notification.Detail)),
            NotificationTopic.SetupRequired => new(Kind(notification), Strings.ToastSetupRequired, MissingText(settings)),
            NotificationTopic.TvDidNotRespond => new(Kind(notification), Strings.ToastTvDidNotRespond, Strings.ToastHdmiSkipped),
            _ => new(Kind(notification), Strings.ToastSteamNotFound, Strings.ToastCheckSteamPath),
        };

    private static string FailureText(string? failureKind) =>
        failureKind == nameof(FailureKind.SteamLinkMissing) ? Strings.ToastSteamLinkMissing : Strings.ToastModeUnchanged;

    private static ToastKind Kind(Notification notification) =>
        notification.Kind switch
        {
            NotificationKind.Success => ToastKind.Success,
            NotificationKind.Warning => ToastKind.Warning,
            NotificationKind.Error => ToastKind.Error,
            _ => ToastKind.Info,
        };

    private static string MissingText(AppSettings settings) =>
        SetupBannerViewModel.FormatMissing(SettingsCompleteness.FindMissing(settings));
}
