using Microsoft.Extensions.Logging;
using TvGameMode.Core.Notifications;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.App.Placeholders;

public sealed class PlaceholderNotificationService(ILogger<PlaceholderNotificationService> logger) : INotificationService
{
    public Task<StepResult> ShowAsync(Notification notification, CancellationToken cancellationToken)
    {
        logger.LogInformation("System notification {Topic} of kind {Kind}", notification.Topic, notification.Kind);
        return Task.FromResult(StepResult.Success);
    }
}
