using NSubstitute;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Services;
using TvGameMode.App.ViewModels.Dashboard;
using TvGameMode.App.ViewModels.Settings;
using TvGameMode.App.ViewModels.Shell;
using TvGameMode.App.ViewModels.Toasts;
using TvGameMode.Core.Gamepad;
using TvGameMode.Core.Input;
using TvGameMode.Core.Tests.Support;
using TvGameMode.Core.Tests.Support.Fakes;
using TvGameMode.Core.Validation;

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
        Catalog = new DeviceCatalog(Coordinator.Switch.Display, Coordinator.Switch.Audio, Ui);
        Session = new SettingsDraftSession();
        Saver = new SettingsSaveService(CreateValidator(), Coordinator.Store, Coordinator.Coordinator, Autostart);
        ScreensAndAudio = new ScreensAndAudioViewModel(Session, Catalog, new ProfileEditorFactory(Session, Catalog), Toasts);
        General = new GeneralSettingsViewModel(Session, Gamepad, Picker, Ui);
        Settings = new SettingsViewModel(Session, Saver, new SettingsTabs(ScreensAndAudio, General), Toasts);
        Pages = new ShellPagesViewModel(Dashboard, Settings);
        Window = new MainWindowViewModel(Header, StatusBar, Pages, Toasts);
    }

    public ObservableTimeProvider Time => Coordinator.Switch.Time;

    public ImmediateUiContext Ui { get; } = new();

    public CoordinatorFixture Coordinator { get; }

    public FakeGamepadService Gamepad { get; }

    public FakeAutostartService Autostart { get; } = new();

    public FakeFileProbe Files { get; } = new(SteamPath);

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

    public DeviceCatalog Catalog { get; }

    public SettingsDraftSession Session { get; }

    public SettingsSaveService Saver { get; }

    public ScreensAndAudioViewModel ScreensAndAudio { get; }

    public GeneralSettingsViewModel General { get; }

    public FakeFilePicker Picker { get; } = new();

    public SettingsViewModel Settings { get; }

    public ShellPagesViewModel Pages { get; }

    public MainWindowViewModel Window { get; }

    public GamepadDevice Pad { get; } = new(Guid.NewGuid(), "Xbox", 0x045E, 0x0B12);

    private static string SteamPath => @"C:\Steam\steam.exe";

    public void Dispose()
    {
        Catalog.Dispose();
        Recording.Dispose();
        _recorder.Dispose();
        _detector.Dispose();
        Toasts.Dispose();
    }

    private SettingsValidator CreateValidator() =>
        new([new DisplayConflictRule(), new SmartTvAddressRule(), new AdbPairingRule(), new SteamPathRule(Files)]);
}
