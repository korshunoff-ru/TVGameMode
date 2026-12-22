using Microsoft.Extensions.Hosting;
using TvGameMode.App.ViewModels.Toasts;
using TvGameMode.Core.Coordination;
using TvGameMode.Core.Notifications;

namespace TvGameMode.App.Hosting;

public sealed class NotificationToastBridge(
    NotificationPublisher publisher,
    IToastService toasts,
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

    private void OnToastRaised(object? sender, Notification notification)
    {
        if (NotificationToasts.For(notification) is { } message)
            toasts.Show(message with { Action = actions.For(notification.Topic) });
    }
}
