using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.Toolkit.Uwp.Notifications;
using TvGameMode.Core.Notifications;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Platform.Shell.Notifications;

internal sealed class ToastNotificationService(ICultureSource cultureSource) : INotificationService
{
    private readonly ToastTexts _texts = new();

    public Task<StepResult> ShowAsync(Notification notification, CancellationToken cancellationToken) =>
        Task.FromResult(Show(notification, cultureSource.Culture));

    private StepResult Show(Notification notification, CultureInfo culture)
    {
        try
        {
            var builder = new ToastContentBuilder().AddText(_texts.Title(culture)).AddText(_texts.Body(notification.Topic, culture));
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
