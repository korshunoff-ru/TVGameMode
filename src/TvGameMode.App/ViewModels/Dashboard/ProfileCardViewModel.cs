using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Resources;
using TvGameMode.App.ViewModels.Common;
using TvGameMode.Core.Coordination;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;

namespace TvGameMode.App.ViewModels.Dashboard;

public sealed partial class ProfileCardViewModel : ObservableObject
{
    private readonly Mode _mode;
    private readonly ModeCoordinator _coordinator;
    private readonly IObservableSettingsStore _settings;
    private readonly IUiContext _ui;

    [ObservableProperty]
    private ProfileCardContent _content;

    [ObservableProperty]
    private bool _isActive;

    [ObservableProperty]
    private bool _isPrimaryButton;

    [ObservableProperty]
    private string? _switchToolTip;

    public ProfileCardViewModel(Mode mode, ModeCoordinator coordinator, IObservableSettingsStore settings, IUiContext ui)
    {
        _mode = mode;
        _coordinator = coordinator;
        _settings = settings;
        _ui = ui;
        _content = ProfileCardFormatter.Format(settings.Current, mode);
        coordinator.StateChanged += (_, _) => _ui.Post(Refresh);
        settings.SettingsChanged += (_, _) => _ui.Post(Refresh);
        Refresh();
    }

    public DeviceIcon Icon => _mode == Mode.Tv ? DeviceIcon.Tv : DeviceIcon.Monitor;

    public string Title => _mode == Mode.Tv ? Strings.DashboardTvMode : Strings.DashboardPcMode;

    public string SwitchText => _mode == Mode.Tv ? Strings.SwitchToTv : Strings.SwitchToPc;

    private bool CanSwitch => _coordinator.State is { IsConfigured: true, IsSwitching: false };

    [RelayCommand(CanExecute = nameof(CanSwitch))]
    private Task SwitchAsync(CancellationToken cancellationToken) => _coordinator.SwitchAsync(_mode, cancellationToken);

    private void Refresh()
    {
        var state = _coordinator.State;
        Content = ProfileCardFormatter.Format(_settings.Current, _mode);
        IsActive = state.IsConfigured && state.ActiveMode == _mode;
        IsPrimaryButton = state.ActiveMode == _mode;
        SwitchToolTip = ToolTipFor(state);
        SwitchCommand.NotifyCanExecuteChanged();
    }

    private string? ToolTipFor(CoordinatorState state) =>
        state switch
        {
            { IsConfigured: false } => Strings.SwitchNeedsSetup,
            _ when state.ActiveMode == _mode => Strings.SwitchReapply,
            _ => null,
        };
}
