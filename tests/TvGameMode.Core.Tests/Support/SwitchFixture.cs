using Microsoft.Extensions.Logging.Abstractions;
using TvGameMode.Core.Audio;
using TvGameMode.Core.Display;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Switching;
using TvGameMode.Core.Switching.Steps;
using TvGameMode.Core.Tests.Support.Fakes;

namespace TvGameMode.Core.Tests.Support;

public sealed class SwitchFixture
{
    public SwitchFixture()
    {
        Tv = new FakeTvController(Log);
        Display = new FakeDisplayService(Log) { Monitors = [MonitorInfoOf("pc-monitor"), MonitorInfoOf("tv-monitor")] };
        Audio = new FakeAudioService(Log) { Endpoints = [EndpointOf("pc-audio"), EndpointOf("tv-audio")] };
        Steam = new FakeSteamService(Log);
        Reachability = new FakeTvReachability(Log);
        WakeOnLan = new FakeWakeOnLan(Log);
        Settings = CreateSettings();
        Store = new FakeSettingsStore(Settings);
        Relocator = new FakeTvAddressRelocator(Store, Log);
        Pipeline = new SwitchPipeline(
            new SwitchPlanFactory(CreateSteps()),
            new StepGuard(NullLogger<StepGuard>.Instance),
            Time,
            NullLogger<SwitchPipeline>.Instance);
    }

    public CallLog Log { get; } = new();

    public ObservableTimeProvider Time { get; } = new();

    public FakeTvController Tv { get; }

    public FakeDisplayService Display { get; }

    public FakeAudioService Audio { get; }

    public FakeSteamService Steam { get; }

    public FakeStreamProbe Stream { get; } = new();

    public FakeTvReachability Reachability { get; }

    public FakeWakeOnLan WakeOnLan { get; }

    public FakeSettingsStore Store { get; }

    public FakeTvAddressRelocator Relocator { get; }

    public SwitchPipeline Pipeline { get; }

    public AppSettings Settings { get; set; }

    public Task<SwitchResult> RunAsync(Mode target, IProgress<SwitchProgress>? progress = null)
    {
        Store.Current = Settings;
        return Pipeline.RunAsync(new SwitchRequest(Settings, target), progress, CancellationToken.None);
    }

    private static MonitorInfo MonitorInfoOf(string id)
    {
        var mode = new VideoMode(SettingsFactory.Resolution("3840x2160"), 60);
        return new MonitorInfo(SettingsFactory.Monitor(id).Id, id, "HDMI", mode, true, [mode]);
    }

    private static AudioEndpoint EndpointOf(string id) => new(SettingsFactory.Audio(id).Id, id, true);

    private static AppSettings CreateSettings()
    {
        var configured = SettingsFactory.Configured();
        return configured with
        {
            PcProfile = configured.PcProfile with { Volume = SettingsFactory.VolumeLevel(35) },
            TvProfile = configured.TvProfile with
            {
                Resolution = SettingsFactory.Resolution("3840x2160"),
                RefreshHz = 120,
                Hdr = HdrSetting.On,
                Volume = SettingsFactory.VolumeLevel(55),
                DisplayDelay = TimeSpan.Zero,
            },
            SmartTv = new SmartTvSettings
            {
                IsEnabled = true,
                Name = "Mi TV 4S",
                Ip = SettingsFactory.Ip("192.168.1.42"),
                Mac = SettingsFactory.Mac("A4:7E:39:1B:C2:08"),
                HdmiInput = 2,
            },
        };
    }

    private IEnumerable<ISwitchStep> CreateSteps()
    {
        var resolver = new TvControllerResolver(new FakeTvControllerFactory(Tv));
        var runner = new TvCommandRunner(Time);
        return
        [
            new EnsureTvAwakeStep(Reachability, WakeOnLan, resolver),
            new RelocateTvStep(new TvRelocation(Relocator, Store), Reachability, resolver),
            new WakeTvStep(resolver, runner),
            new CaptureTvSourceStep(resolver, runner, Store),
            new ConnectTvDisplayStep(new TvInputCommand(resolver, runner), Display),
            new SwitchTvInputStep(new TvInputCommand(resolver, runner)),
            new RestoreTvSourceStep(resolver, runner, Store),
            new CloseBigPictureStep(Steam),
            new ApplyDisplaysStep(Display),
            new DisplayDelayStep(Time),
            new SwitchAudioStep(Audio, Time),
            new SetVolumeStep(Audio),
            new StartSteamStep(Steam, Display, Time),
            new OpenSteamLinkStep(resolver, runner, new SteamLinkConnector(Stream, runner, Time), Time),
            new CloseSteamLinkStep(resolver, runner),
            new StopStreamingStep(Steam),
            new TurnOffMonitorStep(new FakeMonitorPower(Log), Time),
            new WakeMonitorStep(new FakeMonitorPower(Log)),
            new TurnOffTvStep(resolver, runner),
        ];
    }
}
