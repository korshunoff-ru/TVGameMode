using TvGameMode.Core.Coordination;
using TvGameMode.Core.Notifications;
using TvGameMode.Core.Tests.Support.Fakes;

namespace TvGameMode.Core.Tests.Support;

public sealed class CoordinatorFixture
{
    public CoordinatorFixture()
    {
        Switch = new SwitchFixture();
        Store = new FakeSettingsStore(Switch.Settings);
        Publisher = new NotificationPublisher(SystemNotifications, Store, Window);
        Coordinator = new ModeCoordinator(Switch.Pipeline, Store, Publisher);
        Publisher.ToastRaised += (_, notification) => Toasts.Add(notification);
        Coordinator.StateChanged += (_, state) => States.Add(state);
        Coordinator.RefreshConfiguration();
        States.Clear();
    }

    public SwitchFixture Switch { get; }

    public FakeSettingsStore Store { get; }

    public FakeNotificationService SystemNotifications { get; } = new();

    public FakeWindowVisibility Window { get; } = new();

    public NotificationPublisher Publisher { get; }

    public ModeCoordinator Coordinator { get; }

    public List<Notification> Toasts { get; } = [];

    public List<CoordinatorState> States { get; } = [];
}
