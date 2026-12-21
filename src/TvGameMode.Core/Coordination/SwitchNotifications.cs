using TvGameMode.Core.Domain;
using TvGameMode.Core.Notifications;
using TvGameMode.Core.Results;
using TvGameMode.Core.Switching;

namespace TvGameMode.Core.Coordination;

public static class SwitchNotifications
{
    public static IReadOnlyList<Notification> For(Mode target, SwitchResult result)
    {
        var notifications = new List<Notification>();
        if (result.Failures.Any(failure => failure.Kind == FailureKind.TvUnreachable))
            notifications.Add(new Notification(NotificationKind.Warning, NotificationTopic.TvDidNotRespond));

        if (result.Failures.Any(failure => failure.Kind == FailureKind.PairingKeyInvalid))
            notifications.Add(new Notification(NotificationKind.Warning, NotificationTopic.TvPairingLost));

        if (result.Failures.Any(failure => failure.Kind == FailureKind.SteamNotFound))
            notifications.Add(new Notification(NotificationKind.Error, NotificationTopic.SteamNotFound));

        notifications.Add(Summary(target, result));
        return notifications;
    }

    private static Notification Summary(Mode target, SwitchResult result) =>
        result.Outcome switch
        {
            SwitchOutcome.Success => new Notification(
                NotificationKind.Success,
                target == Mode.Tv ? NotificationTopic.SwitchedToTv : NotificationTopic.SwitchedToPc),
            SwitchOutcome.CompletedWithWarnings => new Notification(NotificationKind.Warning, NotificationTopic.SwitchedWithWarnings),
            _ => new Notification(NotificationKind.Error, NotificationTopic.SwitchFailed, result.Failures.FirstOrDefault()?.Kind.ToString()),
        };
}
