using NSubstitute;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Services;
using TvGameMode.App.ViewModels.Shell;
using TvGameMode.App.ViewModels.Toasts;
using TvGameMode.Core.Tests.Support;
using TvGameMode.Core.Tests.Support.Fakes;

namespace TvGameMode.App.Tests.Support;

public sealed class ShellFixture : IDisposable
{
    public ShellFixture()
    {
        Coordinator = new CoordinatorFixture();
        Gamepad = new FakeGamepadService();
        Lifecycle = Substitute.For<IAppLifecycle>();
        Toasts = new ToastCenter(Time, Ui);
        Poller = new SteamStatusPoller(Coordinator.Switch.Steam, Time);
        Indicator = new GamepadIndicatorViewModel(Gamepad, Coordinator.Store, Coordinator.Store, Ui);
        StatusBar = new StatusBarViewModel(Coordinator.Coordinator, Poller, Ui);
        Window = new MainWindowViewModel(Indicator, StatusBar, Toasts, Coordinator.Store, Lifecycle, new AppInfo());
    }

    public ObservableTimeProvider Time => Coordinator.Switch.Time;

    public ImmediateUiContext Ui { get; } = new();

    public CoordinatorFixture Coordinator { get; }

    public FakeGamepadService Gamepad { get; }

    public IAppLifecycle Lifecycle { get; }

    public ToastCenter Toasts { get; }

    public SteamStatusPoller Poller { get; }

    public GamepadIndicatorViewModel Indicator { get; }

    public StatusBarViewModel StatusBar { get; }

    public MainWindowViewModel Window { get; }

    public void Dispose() => Toasts.Dispose();
}
