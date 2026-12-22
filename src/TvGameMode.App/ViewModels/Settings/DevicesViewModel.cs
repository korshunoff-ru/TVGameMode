using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.App.Resources;
using TvGameMode.App.Services;
using TvGameMode.App.ViewModels.Common;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;

namespace TvGameMode.App.ViewModels.Settings;

public sealed class DevicesViewModel : ObservableObject
{
    private readonly SettingsSession _session;
    private readonly DeviceCatalog _catalog;
    private IReadOnlyList<DeviceOption> _pcMonitorOptions = [];
    private IReadOnlyList<DeviceOption> _tvMonitorOptions = [];

    public DevicesViewModel(SettingsSession session, DeviceCatalog catalog, ProfileEditorFactory profiles)
    {
        _session = session;
        _catalog = catalog;
        PcProfile = profiles.Create(Mode.Pc);
        TvProfile = profiles.Create(Mode.Tv);
        RefreshCommand = new AsyncRelayCommand(catalog.RefreshQuietlyAsync);
        SwapCommand = new RelayCommand(Swap);
        session.Changed += (_, _) => Refresh();
        catalog.Changed += (_, _) => Refresh();
        Refresh();
    }

    public AsyncRelayCommand RefreshCommand { get; }

    public RelayCommand SwapCommand { get; }

    public ProfileEditorViewModel PcProfile { get; }

    public ProfileEditorViewModel TvProfile { get; }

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

    private void Swap() =>
        _session.Update(settings => DraftNormalizer.Normalize(WithSwappedRoles(settings), _catalog.Monitors));

    private static AppSettings WithSwappedRoles(AppSettings settings) =>
        settings with
        {
            Displays = new DisplayAssignment { Pc = settings.Displays.Tv, Tv = settings.Displays.Pc },
            PcProfile = settings.PcProfile with { Audio = settings.TvProfile.Audio },
            TvProfile = settings.TvProfile with { Audio = settings.PcProfile.Audio },
        };

    private void SelectMonitor(string? id, Func<MonitorSelection, DisplayAssignment> assign)
    {
        var option = _pcMonitorOptions.Concat(_tvMonitorOptions).FirstOrDefault(candidate => candidate.Id == id);
        if (option is not { IsEnabled: true } || !MonitorId.TryCreate(option.Id, out var monitorId))
            return;

        var selection = new MonitorSelection(monitorId, option.Name);
        _session.Update(settings => DraftNormalizer.Normalize(settings with { Displays = assign(selection) }, _catalog.Monitors));
    }

    private void Refresh()
    {
        var displays = _session.Current.Displays;
        Replace(ref _pcMonitorOptions, DeviceOptions.Monitors(_catalog.Monitors, displays.Pc, displays.Tv, Strings.MonitorTakenAsTv), nameof(PcMonitorOptions));
        Replace(ref _tvMonitorOptions, DeviceOptions.Monitors(_catalog.Monitors, displays.Tv, displays.Pc, Strings.MonitorTakenAsPc), nameof(TvMonitorOptions));
        OnPropertyChanged(nameof(PcMonitorId));
        OnPropertyChanged(nameof(TvMonitorId));
    }

    private void Replace(ref IReadOnlyList<DeviceOption> field, IReadOnlyList<DeviceOption> next, string propertyName)
    {
        if (field.SequenceEqual(next))
            return;

        field = next;
        OnPropertyChanged(propertyName);
    }
}
