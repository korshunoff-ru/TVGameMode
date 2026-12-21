using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.App.Resources;
using TvGameMode.App.ViewModels.Common;
using TvGameMode.App.ViewModels.Toasts;
using TvGameMode.Core.Domain;

namespace TvGameMode.App.ViewModels.Gallery;

public sealed partial class GalleryViewModel(IToastService toasts) : ObservableObject
{
    private const double SampleDelay = 2.0;
    private const double MinimumDelay = 0.0;
    private const double MaximumDelay = 10.0;

    [ObservableProperty]
    private Topology _topology = Topology.External;

    [ObservableProperty]
    private string? _monitorId = "tv";

    [ObservableProperty]
    private string? _emptyId;

    [ObservableProperty]
    private string? _hdmiId = "1";

    [ObservableProperty]
    private double _delay = SampleDelay;

    [ObservableProperty]
    private double _minimumValue = MinimumDelay;

    [ObservableProperty]
    private double _maximumValue = MaximumDelay;

    [ObservableProperty]
    private bool _isToggled = true;

    [ObservableProperty]
    private double _volume = 35;

    [ObservableProperty]
    private string _ipText = "999.1.1.1";

    public IReadOnlyList<ChoiceItem<Topology>> Topologies { get; } =
    [
        new(Topology.Internal, Strings.TopologyInternal),
        new(Topology.External, Strings.TopologyExternal),
        new(Topology.Extend, Strings.TopologyExtend),
        new(Topology.Clone, Strings.TopologyClone),
    ];

    public IReadOnlyList<DeviceOption> Monitors { get; } =
    [
        new("pc", Strings.GalleryDemoMonitor, Strings.GalleryDemoMonitorDescription, DeviceIcon.Monitor, DeviceStatus.Online, Strings.GalleryDemoTaken),
        new("tv", Strings.GalleryDemoTv, Strings.GalleryDemoTvDescription, DeviceIcon.Tv, DeviceStatus.Online),
        new("off", Strings.GalleryDemoOffline, Strings.GalleryDemoOfflineDescription, DeviceIcon.Tv, DeviceStatus.Offline),
    ];

    public IReadOnlyList<DeviceOption> HdmiInputs { get; } =
    [
        new("1", "HDMI 1", Strings.GalleryDemoHdmiDescription, DeviceIcon.Hdmi),
        new("2", "HDMI 2", Strings.GalleryDemoHdmiDescription, DeviceIcon.Hdmi),
    ];

    [RelayCommand]
    private void ShowToast(ToastKind kind) => toasts.Show(new ToastMessage(kind, TitleOf(kind), Strings.GalleryToastBody));

    private static string TitleOf(ToastKind kind) =>
        kind switch
        {
            ToastKind.Success => Strings.GalleryToastSuccess,
            ToastKind.Warning => Strings.GalleryToastWarning,
            ToastKind.Error => Strings.GalleryToastError,
            _ => Strings.GalleryToastInfo,
        };
}
