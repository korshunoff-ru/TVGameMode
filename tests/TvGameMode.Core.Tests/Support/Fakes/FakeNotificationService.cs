using TvGameMode.Core.Notifications;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Core.Tests.Support.Fakes;

public sealed class FakeNotificationService : INotificationService
{
    public List<Notification> Sent { get; } = [];

    public Task<StepResult> ShowAsync(Notification notification, CancellationToken cancellationToken)
    {
        Sent.Add(notification);
        return Task.FromResult(StepResult.Success);
    }
}
