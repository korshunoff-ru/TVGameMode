using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Resources;
using TvGameMode.App.ViewModels.Common;
using TvGameMode.App.ViewModels.SmartTv;
using TvGameMode.Core.Coordination;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Settings;

namespace TvGameMode.App.ViewModels.Tray;

public sealed partial class TrayViewModel : ObservableObject
{
    private readonly TrayMenuActions _actions;
    private readonly ModeCoordinator _coordinator;
    private readonly IObservableSettingsStore _settings;
    private readonly IUiContext _ui;

    [ObservableProperty]
    private bool _isVisible;

    [ObservableProperty]
    private string _toolTipText = string.Empty;

    [ObservableProperty]
    private string _header = string.Empty;

    [ObservableProperty]
    private TrayHeaderTone _headerTone;

    [ObservableProperty]
    private bool _isPcChecked;

    [ObservableProperty]
    private bool _isTvChecked;

    [ObservableProperty]
    private DeviceIcon _icon = DeviceIcon.Monitor;

    [ObservableProperty]
    private bool _isAnimating;

    public TrayViewModel(TrayMenuActions actions, ModeCoordinator coordinator, IObservableSettingsStore settings, IUiContext ui)
    {
        _actions = actions;
        _coordinator = coordinator;
        _settings = settings;
        _ui = ui;
        coordinator.StateChanged += (_, _) => _ui.Post(Refresh);
        settings.SettingsChanged += (_, _) => _ui.Post(Refresh);
        Refresh();
    }

    private bool AreModesEnabled => _coordinator.State is { IsConfigured: true, IsSwitching: false };

    [RelayCommand(CanExecute = nameof(AreModesEnabled))]
    private Task SwitchToPcAsync(CancellationToken cancellationToken) => _actions.SwitchAsync(Mode.Pc, cancellationToken);

    [RelayCommand(CanExecute = nameof(AreModesEnabled))]
    private Task SwitchToTvAsync(CancellationToken cancellationToken) => _actions.SwitchAsync(Mode.Tv, cancellationToken);

    [RelayCommand]
    private void ShowWindow() => _actions.ShowWindow();

    [RelayCommand]
    private void OpenSettings() => _actions.OpenSettings();

    [RelayCommand]
    private Task ExitAsync(CancellationToken cancellationToken) => _actions.ExitAsync(cancellationToken);

    private void Refresh()
    {
        var state = _coordinator.State;
        var mode = state.IsConfigured ? state.ActiveMode : null;
        IsVisible = _settings.Current.App.TrayIcon;
        (Header, HeaderTone) = DescribeHeader(state, _settings.Current);
        ToolTipText = ToolTipFor(state);
        IsPcChecked = mode == Mode.Pc;
        IsTvChecked = mode == Mode.Tv;
        Icon = state.ActiveMode == Mode.Tv ? DeviceIcon.Tv : DeviceIcon.Monitor;
        IsAnimating = state.IsSwitching;
        SwitchToPcCommand.NotifyCanExecuteChanged();
        SwitchToTvCommand.NotifyCanExecuteChanged();
    }

    private static (string Text, TrayHeaderTone Tone) DescribeHeader(CoordinatorState state, AppSettings settings) =>
        state switch
        {
            { IsConfigured: false } => (Strings.TrayNotConfigured, TrayHeaderTone.Warning),
            { ActiveMode: Mode.Tv } => (string.Format(CultureInfo.CurrentCulture, Strings.TrayModeTv, TvName(settings)), TrayHeaderTone.Active),
            { ActiveMode: Mode.Pc } => (Strings.TrayModePc, TrayHeaderTone.Active),
            _ => (Strings.TrayModeUnknown, TrayHeaderTone.Neutral),
        };

    private static string TvName(AppSettings settings) =>
        settings.SmartTv.IsEnabled ? TvDisplayName.Of(settings.SmartTv) : settings.Displays.Tv?.Name ?? string.Empty;

    private static string ToolTipFor(CoordinatorState state) =>
        state switch
        {
            { IsConfigured: false } => Strings.TrayTooltipNotConfigured,
            { ActiveMode: Mode.Tv } => Strings.TrayTooltipTv,
            { ActiveMode: Mode.Pc } => Strings.TrayTooltipPc,
            _ => Strings.TrayTooltipUnknown,
        };
}
