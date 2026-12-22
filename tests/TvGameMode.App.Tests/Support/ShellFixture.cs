using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Localization;
using TvGameMode.App.Logging;
using TvGameMode.App.Services;
using TvGameMode.App.ViewModels.Dashboard;
using TvGameMode.App.ViewModels.Logs;
using TvGameMode.App.ViewModels.Settings;
using TvGameMode.App.ViewModels.Shell;
using TvGameMode.App.ViewModels.SmartTv;
using TvGameMode.App.ViewModels.Toasts;
using TvGameMode.App.ViewModels.Tray;
using TvGameMode.Core.Gamepad;
using TvGameMode.Core.Input;
using TvGameMode.Core.Switching;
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
        Catalog = new DeviceCatalog(Coordinator.Switch.Display, Coordinator.Switch.Audio, Ui, NullLogger<DeviceCatalog>.Instance);
        UiCulture = Substitute.For<IUiCulture>();
        LocalizedResources = Substitute.For<ILocalizedResources>();
        Bindings = Substitute.For<IBindingRefresher>();
        var languages = new LanguageCatalog();
        var languageResolver = new LanguageResolver(languages);
        Switcher = new LanguageSwitcher(languageResolver, new LanguageApplier(UiCulture, LocalizedResources), Coordinator.Store, LanguageAware, Bindings, Catalog);
        Language = new LanguageViewModel(languages, languageResolver, Switcher, Coordinator.Store);
        Header = new HeaderViewModel(Indicator, Language, new AppInfo(), Coordinator.Store, Lifecycle);
        _detector = new ComboDetector(Gamepad, Coordinator.Store, Time);
        _recorder = new ComboRecorder(Gamepad, Coordinator.Store, _detector, Time);
        Recording = new ComboRecordingController(_recorder, Coordinator.Store, Gamepad, Coordinator.Coordinator);
        Combo = new ComboPanelViewModel(Recording, Coordinator.Coordinator, Toasts, Ui);
        Banner = new SetupBannerViewModel(Coordinator.Store, Ui);
        var cards = new ProfileCardFactory(Coordinator.Coordinator, Coordinator.Store, Ui);
        Dashboard = new DashboardViewModel(Banner, cards, new SwitchProgressViewModel(Coordinator.Coordinator, Ui), Combo);
        RefreshDevices();
        Session = new SettingsDraftSession();
        Validator = CreateValidator();
        Saver = new SettingsSaveService(Validator, Coordinator.Store, Coordinator.Coordinator, Autostart, new InstalledPathsFiller(Coordinator.Switch.Steam, Toolchain));
        ScreensAndAudio = new ScreensAndAudioViewModel(Session, Catalog, new ProfileEditorFactory(Session, Catalog), Toasts);
        General = new GeneralSettingsViewModel(Session, Gamepad, Picker, Ui);
        Draft = new TvDraft(Session, Validator, Coordinator.Store);
        TvFactory = new FakeTvControllerFactory(Coordinator.Switch.Tv);
        var resolver = new TvControllerResolver(TvFactory);
        var reporter = new TvReporter(Toasts, NullLogger<TvReporter>.Instance);
        var tests = new TvTests(
            new TvWakeTest(resolver, Coordinator.Switch.WakeOnLan, Coordinator.Switch.Reachability),
            new TvHdmiTest(resolver, new TvCommandRunner(Time)));
        SmartTv = new SmartTvViewModel(
            Draft,
            new SmartTvParts(
                new TvDiscoveryViewModel(Discovery, Draft, reporter),
                new TvPairingViewModel(Draft, new TvPairingService(Draft, resolver, reporter), Picker),
                new TvTestsViewModel(tests, Draft, reporter),
                new AdbToolsViewModel(Draft, Toolchain, reporter),
                new TvInputProbe(resolver, new TvCommandRunner(Time)),
                new TvSteamLinkProbe(resolver, new TvCommandRunner(Time))));
        LogFiles = new LogFileService(new AppDirectories(LogDirectory, LogDirectory), Folders, NullLogger<LogFileService>.Instance);
        Logs = new LogsViewModel(new LogFeed(LogBuffer, Ui), LogFiles, Clipboard, Toasts);
        Settings = new SettingsViewModel(Session, Saver, new SettingsTabs(ScreensAndAudio, SmartTv, General, Logs), Toasts);
        Pages = new ShellPagesViewModel(Dashboard, Settings);
        Window = new MainWindowViewModel(Header, StatusBar, Pages, Toasts);
        Tray = new TrayViewModel(new TrayMenuActions(Window, Coordinator.Coordinator, Lifecycle), Coordinator.Coordinator, Coordinator.Store, Ui);
    }

    public List<ILanguageAware> LanguageAware { get; } = [];

    public IUiCulture UiCulture { get; }

    public ILocalizedResources LocalizedResources { get; }

    public IBindingRefresher Bindings { get; }

    public LanguageSwitcher Switcher { get; }

    public LanguageViewModel Language { get; }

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

    public SettingsValidator Validator { get; }

    public TvDraft Draft { get; }

    public FakeTvControllerFactory TvFactory { get; }

    public SmartTvViewModel SmartTv { get; }

    public FakeTvDiscovery Discovery { get; } = new();

    public FakeAdbToolchain Toolchain { get; } = new();

    public FakeFilePicker Picker { get; } = new();

    public FakeClipboardService Clipboard { get; } = new();

    public FakeFolderOpener Folders { get; } = new();

    public LogBuffer LogBuffer { get; } = new();

    public string LogDirectory { get; } = Path.Combine(Path.GetTempPath(), "TvGameModeTests", Guid.NewGuid().ToString("N"));

    public LogFileService LogFiles { get; }

    public LogsViewModel Logs { get; }

    public SettingsViewModel Settings { get; }

    public ShellPagesViewModel Pages { get; }

    public MainWindowViewModel Window { get; }

    public TrayViewModel Tray { get; }

    public GamepadDevice Pad { get; } = new(Guid.NewGuid(), "Xbox", 0x045E, 0x0B12);

    private static string SteamPath => @"C:\Steam\steam.exe";

    public void RefreshDevices() => Catalog.RefreshAsync().GetAwaiter().GetResult();

    public void Dispose()
    {
        Catalog.Dispose();
        Recording.Dispose();
        _recorder.Dispose();
        _detector.Dispose();
        Toasts.Dispose();
        if (Directory.Exists(LogDirectory))
            Directory.Delete(LogDirectory, recursive: true);
    }

    private SettingsValidator CreateValidator() =>
        new([new DisplayConflictRule(), new SmartTvAddressRule(), new AdbPairingRule(), new AdbPathRule(Files), new SteamPathRule(Files)]);
}
