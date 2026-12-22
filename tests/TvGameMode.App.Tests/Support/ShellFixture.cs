using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Localization;
using TvGameMode.App.Logging;
using TvGameMode.App.Services;
using TvGameMode.App.ViewModels.Dashboard;
using TvGameMode.App.ViewModels.Logs;
using TvGameMode.App.ViewModels.Settings;
using TvGameMode.App.ViewModels.Setup;
using TvGameMode.App.ViewModels.Shell;
using TvGameMode.App.ViewModels.SmartTv;
using TvGameMode.App.ViewModels.Toasts;
using TvGameMode.App.ViewModels.Tray;
using TvGameMode.Core.Gamepad;
using TvGameMode.Core.Input;
using TvGameMode.Core.Security;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Switching;
using TvGameMode.Core.Tests.Support;
using TvGameMode.Core.Tests.Support.Fakes;
using TvGameMode.Core.Updates;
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
        Indicator = new GamepadIndicatorViewModel(Gamepad, Coordinator.Store, Ui);
        Catalog = new DeviceCatalog(Coordinator.Switch.Display, Coordinator.Switch.Audio, Ui, NullLogger<DeviceCatalog>.Instance);
        UiCulture = Substitute.For<IUiCulture>();
        LocalizedResources = Substitute.For<ILocalizedResources>();
        Bindings = Substitute.For<IBindingRefresher>();
        var languages = new LanguageCatalog();
        var languageResolver = new LanguageResolver(languages);
        Switcher = new LanguageSwitcher(languageResolver, new LanguageApplier(UiCulture, LocalizedResources), Coordinator.Store, LanguageAware, Bindings, Catalog);
        Language = new LanguageViewModel(languages, languageResolver, Switcher, Coordinator.Store);
        Updates = new UpdateService(new InstalledApp(ReleaseVersion.Parse("1.0.0")!, "app.exe", CanUpdate: true), Releases, Packages, NullLogger<UpdateService>.Instance);
        var headerUpdate = new HeaderUpdateViewModel(Updates, new UpdateRestart(Handover, Lifecycle), Toasts, Ui);
        Header = new HeaderViewModel(Language, Coordinator.Store, Lifecycle, TrayNotice, headerUpdate, new AppInfo());
        _detector = new ComboDetector(Gamepad, Coordinator.Store, Time);
        _recorder = new ComboRecorder(Gamepad, Coordinator.Store, _detector, Time);
        Recording = new ComboRecordingController(_recorder, Coordinator.Store, Gamepad, Coordinator.Coordinator);
        Combo = new ComboPanelViewModel(Recording, Coordinator.Coordinator, Indicator, Toasts, Ui);
        Scene = new SceneViewModel(Coordinator.Coordinator, Coordinator.Store, Ui);
        Panel = new SwitchPanelViewModel(Coordinator.Coordinator, Coordinator.Store, Ui);
        Dashboard = new DashboardViewModel(Scene, Panel, new SwitchProgressViewModel(Coordinator.Coordinator, Ui), Combo);
        RefreshDevices();
        var saver = new SettingsSaver(Coordinator.Store, Coordinator.Coordinator, Autostart, Toasts, NullLogger<SettingsSaver>.Instance);
        Session = new SettingsSession(Coordinator.Store, saver, CreateValidator(), Ui);
        Devices = new DevicesViewModel(Session, Catalog, new ProfileEditorFactory(Session, Catalog));
        PlayOnTv = new PlayOnTvViewModel(Session, Devices);
        BackToPc = new BackToPcViewModel(Session, Devices);
        AppPage = new AppPageViewModel(Session, Gamepad, Picker, Coordinator.Switch.Steam, Ui, new AboutViewModel(new AppInfo(), Links, Updates, Ui));
        Draft = new TvDraft(Session);
        TvFactory = new FakeTvControllerFactory(Coordinator.Switch.Tv);
        var resolver = new TvControllerResolver(TvFactory);
        var reporter = new TvReporter(NullLogger<TvReporter>.Instance);
        var tests = new TvTests(
            new TvWakeTest(resolver, Coordinator.Switch.WakeOnLan, Coordinator.Switch.Reachability),
            new TvHdmiTest(resolver, new TvCommandRunner(Time)));
        var parts = new SmartTvParts(
            new TvDiscoveryViewModel(Discovery, Draft, reporter),
            new TvPairingViewModel(Draft, new TvPairingService(Draft, resolver, reporter), Picker),
            new TvTestsViewModel(tests, Draft, reporter),
            new AdbToolsViewModel(Draft, Toolchain, reporter, Links),
            new TvInputProbe(resolver, new TvCommandRunner(Time)),
            new TvSteamLinkProbe(resolver, new TvCommandRunner(Time)));
        TvConnection = new TvConnectionViewModel(Draft, new SmartTvViewModel(Draft, parts), parts, reporter);
        LogFiles = new LogFileService(new AppDirectories(LogDirectory, LogDirectory, LogDirectory), Folders, NullLogger<LogFileService>.Instance);
        Logs = new LogsViewModel(new LogFeed(LogBuffer, Ui), LogFiles, Clipboard, Time);
        Settings = new SettingsViewModel(Session, new SettingsPages(PlayOnTv, BackToPc, TvConnection, AppPage, Logs));
        var wizard = new SetupWizardViewModel(Session, new SetupPages(new WelcomeViewModel(Time, Ui), new SetupScreensViewModel(Session, Catalog, Devices), new SetupComboViewModel(Recording, Indicator, Ui), TvConnection, new SetupFinishViewModel(Session)));
        Pages = new ShellPagesViewModel(Dashboard, Settings, wizard, Coordinator.Coordinator, Ui);
        Window = new MainWindowViewModel(Header, Pages, Toasts);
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

    public ITrayNotice TrayNotice { get; } = Substitute.For<ITrayNotice>();

    public IUpdateHandover Handover { get; } = Substitute.For<IUpdateHandover>();

    public ToastCenter Toasts { get; }

    public GamepadIndicatorViewModel Indicator { get; }

    public HeaderViewModel Header { get; }

    public ComboRecordingController Recording { get; }

    public ComboPanelViewModel Combo { get; }

    public SceneViewModel Scene { get; }

    public SwitchPanelViewModel Panel { get; }

    public DashboardViewModel Dashboard { get; }

    public DeviceCatalog Catalog { get; }

    public SettingsSession Session { get; }

    public DevicesViewModel Devices { get; }

    public PlayOnTvViewModel PlayOnTv { get; }

    public BackToPcViewModel BackToPc { get; }

    public AppPageViewModel AppPage { get; }

    public TvDraft Draft { get; }

    public FakeTvControllerFactory TvFactory { get; }

    public TvConnectionViewModel TvConnection { get; }

    public SmartTvViewModel SmartTv => TvConnection.Parameters;

    public FakeTvDiscovery Discovery { get; } = new();

    public FakeAdbToolchain Toolchain { get; } = new();

    public FakeFilePicker Picker { get; } = new();

    public FakeReleaseFeed Releases { get; } = new();

    public FakeUpdatePackages Packages { get; } = new();

    public UpdateService Updates { get; }

    public FakeLinkOpener Links { get; } = new();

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

    public Task ConnectTvAsync() =>
        Coordinator.Store.UpdateAsync(
            settings => settings with
            {
                Pairings = settings.Pairings.SetItem(new PairingKey(SettingsFactory.Ip("192.168.1.42")), new Secret("key")),
            },
            CancellationToken.None);

    public void Dispose()
    {
        Catalog.Dispose();
        Updates.Dispose();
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
