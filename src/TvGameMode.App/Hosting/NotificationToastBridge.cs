using Microsoft.Extensions.Hosting;
using TvGameMode.App.ViewModels.Toasts;
using TvGameMode.Core.Coordination;
using TvGameMode.Core.Notifications;
using TvGameMode.Core.Ports;

namespace TvGameMode.App.Hosting;

public sealed class NotificationToastBridge(
    NotificationPublisher publisher,
    IToastService toasts,
    ISettingsAccessor settings,
    NotificationToastActions actions) : IHostedService
{
    public Task StartAsync(CancellationToken cancellationToken)
    {
        publisher.ToastRaised += OnToastRaised;
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        publisher.ToastRaised -= OnToastRaised;
        return Task.CompletedTask;
    }

    private void OnToastRaised(object? sender, Notification notification) =>
        toasts.Show(NotificationToasts.For(notification, settings.Current) with { Action = actions.For(notification.Topic) });
}
