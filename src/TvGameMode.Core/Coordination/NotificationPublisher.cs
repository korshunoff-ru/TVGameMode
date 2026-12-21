using TvGameMode.Core.Notifications;
using TvGameMode.Core.Ports;

namespace TvGameMode.Core.Coordination;

public sealed class NotificationPublisher(INotificationService system, ISettingsAccessor settings, IWindowVisibility window)
{
    public event EventHandler<Notification>? ToastRaised;

    public async Task PublishAsync(Notification notification, CancellationToken cancellationToken)
    {
        ToastRaised?.Invoke(this, notification);
        if (ShouldShowSystemNotification(notification))
            await system.ShowAsync(notification, cancellationToken).ConfigureAwait(false);
    }

    private bool ShouldShowSystemNotification(Notification notification) =>
        window.IsHidden && (settings.Current.App.Notifications || notification.Kind == NotificationKind.Error);
}
