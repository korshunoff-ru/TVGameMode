using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.App.Resources;
using TvGameMode.App.Services;
using TvGameMode.App.ViewModels.Common;
using TvGameMode.App.ViewModels.Toasts;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;

namespace TvGameMode.App.ViewModels.Settings;

public sealed class ScreensAndAudioViewModel : ObservableObject
{
    private readonly SettingsDraftSession _session;
    private readonly DeviceCatalog _catalog;
    private readonly IToastService _toasts;
    private IReadOnlyList<DeviceOption> _pcMonitorOptions = [];
    private IReadOnlyList<DeviceOption> _tvMonitorOptions = [];

    public ScreensAndAudioViewModel(SettingsDraftSession session, DeviceCatalog catalog, ProfileEditorFactory profiles, IToastService toasts)
    {
        _session = session;
        _catalog = catalog;
        _toasts = toasts;
        PcProfile = profiles.Create(Mode.Pc);
        TvProfile = profiles.Create(Mode.Tv);
        RefreshCommand = new AsyncRelayCommand(RefreshDevicesAsync);
        session.Changed += (_, _) => Refresh();
        catalog.Changed += (_, _) => Refresh();
        Refresh();
    }

    public AsyncRelayCommand RefreshCommand { get; }

    public ProfileEditorViewModel PcProfile { get; }

    public ProfileEditorViewModel TvProfile { get; }

    public bool IsUsed => !IsUnused;

    public bool IsUnused => _session.Current.SmartTv.IsStreaming;

    public IReadOnlyList<DeviceOption> PcMonitorOptions => _pcMonitorOptions;

    public IReadOnlyList<DeviceOption> TvMonitorOptions => _tvMonitorOptions;

    public string? PcMonitorId
    {
        get => _session.Current.Displays.Pc?.Id.Value;
        set => SelectMonitor(value, selection => _session.Current.Displays with { Pc = selection });
    }

    public string? TvMonitorId
    {
        get => _session.Current.Displays.Tv?.Id.Value;
        set => SelectMonitor(value, selection => _session.Current.Displays with { Tv = selection });
    }

    public bool AlsoSetCommunications
    {
        get => _session.Current.Audio.AlsoSetCommunications;
        set => _session.Update(settings => settings with { Audio = settings.Audio with { AlsoSetCommunications = value } });
    }

    private void SelectMonitor(string? id, Func<MonitorSelection, DisplayAssignment> assign)
    {
        var option = _pcMonitorOptions.Concat(_tvMonitorOptions).FirstOrDefault(candidate => candidate.Id == id);
        if (option is not { IsEnabled: true } || !MonitorId.TryCreate(option.Id, out var monitorId))
            return;

        var selection = new MonitorSelection(monitorId, option.Name);
        _session.Update(settings => DraftNormalizer.Normalize(settings with { Displays = assign(selection) }, _catalog.Monitors));
    }

    private async Task RefreshDevicesAsync(CancellationToken cancellationToken)
    {
        await _catalog.RefreshAsync(cancellationToken);
        _toasts.Show(new ToastMessage(ToastKind.Success, Strings.ToastDevicesRefreshedTitle, Strings.ToastDevicesRefreshedBody));
    }

    private void Refresh()
    {
        var displays = _session.Current.Displays;
        Replace(ref _pcMonitorOptions, DeviceOptions.Monitors(_catalog.Monitors, displays.Pc, displays.Tv, Strings.MonitorTakenAsTv), nameof(PcMonitorOptions));
        Replace(ref _tvMonitorOptions, DeviceOptions.Monitors(_catalog.Monitors, displays.Tv, displays.Pc, Strings.MonitorTakenAsPc), nameof(TvMonitorOptions));
        OnPropertyChanged(nameof(PcMonitorId));
        OnPropertyChanged(nameof(TvMonitorId));
        OnPropertyChanged(nameof(AlsoSetCommunications));
        OnPropertyChanged(nameof(IsUsed));
        OnPropertyChanged(nameof(IsUnused));
    }

    private void Replace(ref IReadOnlyList<DeviceOption> field, IReadOnlyList<DeviceOption> next, string propertyName)
    {
        if (field.SequenceEqual(next))
            return;

        field = next;
        OnPropertyChanged(propertyName);
    }
}
