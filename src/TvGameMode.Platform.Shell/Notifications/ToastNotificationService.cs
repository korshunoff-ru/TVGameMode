using System.Runtime.InteropServices;
using Microsoft.Toolkit.Uwp.Notifications;
using TvGameMode.Core.Notifications;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Platform.Shell.Notifications;

internal sealed class ToastNotificationService : INotificationService
{
    public Task<StepResult> ShowAsync(Notification notification, CancellationToken cancellationToken) =>
        Task.FromResult(Show(notification));

    private static StepResult Show(Notification notification)
    {
        try
        {
            var builder = new ToastContentBuilder().AddText(ToastTexts.Title).AddText(ToastTexts.Body(notification.Topic));
            if (notification.Detail is { Length: > 0 } detail)
                builder.AddText(detail);

            builder.Show();
            return StepResult.Success;
        }
        catch (Exception exception) when (exception is COMException or InvalidOperationException)
        {
            return StepResult.Failed(new StepFailure(FailureKind.NotificationFailed, exception.Message));
        }
    }
}
