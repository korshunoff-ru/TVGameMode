using TvGameMode.Core.Notifications;
using TvGameMode.Core.Results;

namespace TvGameMode.Core.Ports;

public interface INotificationService
{
    Task<StepResult> ShowAsync(Notification notification, CancellationToken cancellationToken);
}
