using NSubstitute;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Services;
using TvGameMode.App.ViewModels.Dashboard;
using TvGameMode.App.ViewModels.Shell;
using TvGameMode.App.ViewModels.Toasts;
using TvGameMode.Core.Gamepad;
using TvGameMode.Core.Input;
using TvGameMode.Core.Tests.Support;
using TvGameMode.Core.Tests.Support.Fakes;

namespace TvGameMode.App.Tests.Support;

public sealed class ShellFixture : IDisposable
{
    private readonly ComboDetector _detector;
    private readonly ComboRecorder _recorder;

    public ShellFixture()
    {
        Coordinator = new CoordinatorFixture();
        Gamepad = new FakeGamepadService();
        Lifecycle = Substitute.For<IAppLifecycle>();
        Toasts = new ToastCenter(Time, Ui);
        Poller = new SteamStatusPoller(Coordinator.Switch.Steam, Time);
        Indicator = new GamepadIndicatorViewModel(Gamepad, Coordinator.Store, Ui);
        StatusBar = new StatusBarViewModel(Coordinator.Coordinator, Poller, Ui);
        Header = new HeaderViewModel(Indicator, new AppInfo(), Coordinator.Store, Lifecycle);
        _detector = new ComboDetector(Gamepad, Coordinator.Store, Time);
        _recorder = new ComboRecorder(Gamepad, Coordinator.Store, _detector, Time);
        Recording = new ComboRecordingController(_recorder, Coordinator.Store, Gamepad, Coordinator.Coordinator);
        Combo = new ComboPanelViewModel(Recording, Coordinator.Coordinator, Toasts, Ui);
        Banner = new SetupBannerViewModel(Coordinator.Store, Ui);
        var cards = new ProfileCardFactory(Coordinator.Coordinator, Coordinator.Store, Ui);
        Dashboard = new DashboardViewModel(Banner, cards, new SwitchProgressViewModel(Coordinator.Coordinator, Ui), Combo);
        Pages = new ShellPagesViewModel(Dashboard);
        Window = new MainWindowViewModel(Header, StatusBar, Pages, Toasts);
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

    public HeaderViewModel Header { get; }

    public ComboRecordingController Recording { get; }

    public ComboPanelViewModel Combo { get; }

    public SetupBannerViewModel Banner { get; }

    public DashboardViewModel Dashboard { get; }

    public ShellPagesViewModel Pages { get; }

    public MainWindowViewModel Window { get; }

    public GamepadDevice Pad { get; } = new(Guid.NewGuid(), "Xbox", 0x045E, 0x0B12);

    public void Dispose()
    {
        Recording.Dispose();
        _recorder.Dispose();
        _detector.Dispose();
        Toasts.Dispose();
    }
}
