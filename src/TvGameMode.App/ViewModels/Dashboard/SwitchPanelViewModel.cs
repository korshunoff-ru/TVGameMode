using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Localization;
using TvGameMode.App.Resources;
using TvGameMode.Core.Coordination;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;

namespace TvGameMode.App.ViewModels.Dashboard;

public sealed partial class SwitchPanelViewModel : ObservableObject, ILanguageAware
{
    private readonly ModeCoordinator _coordinator;
    private readonly IObservableSettingsStore _settings;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasProblem), nameof(NeedsConnection), nameof(HasLogLink))]
    private HomeMessage _message;

    [ObservableProperty]
    private bool _isModeKnown;

    [ObservableProperty]
    private string _mainText = string.Empty;

    [ObservableProperty]
    private string _reapplyText = string.Empty;

    public SwitchPanelViewModel(ModeCoordinator coordinator, IObservableSettingsStore settings, IUiContext ui)
    {
        _coordinator = coordinator;
        _settings = settings;
        _message = HomeMessageFormatter.Of(coordinator.State, settings.Current);
        coordinator.StateChanged += (_, _) => ui.Post(Refresh);
        settings.SettingsChanged += (_, _) => ui.Post(Refresh);
        Refresh();
    }

    public event EventHandler? OpenLogRequested;

    public event EventHandler? ConnectRequested;

    public bool HasProblem => Message.Tone != HomeMessageTone.Neutral;

    public bool NeedsConnection => HasProblem && HomeMessageFormatter.NeedsConnection(_settings.Current);

    public bool HasLogLink => HasProblem && !NeedsConnection;

    private bool CanSwitch => _coordinator.State is { IsConfigured: true, IsSwitching: false };

    public void OnLanguageChanged() => Refresh();

    [RelayCommand(CanExecute = nameof(CanSwitch))]
    private Task ToggleAsync(CancellationToken cancellationToken) => _coordinator.ToggleAsync(cancellationToken);

    [RelayCommand(CanExecute = nameof(CanSwitch))]
    private Task ReapplyAsync(CancellationToken cancellationToken) =>
        _coordinator.State.ActiveMode is { } mode ? _coordinator.SwitchAsync(mode, cancellationToken) : Task.CompletedTask;

    [RelayCommand(CanExecute = nameof(CanSwitch))]
    private Task SwitchToPcAsync(CancellationToken cancellationToken) => _coordinator.SwitchAsync(Mode.Pc, cancellationToken);

    [RelayCommand(CanExecute = nameof(CanSwitch))]
    private Task SwitchToTvAsync(CancellationToken cancellationToken) => _coordinator.SwitchAsync(Mode.Tv, cancellationToken);

    [RelayCommand]
    private void OpenLog() => OpenLogRequested?.Invoke(this, EventArgs.Empty);

    [RelayCommand]
    private void Connect() => ConnectRequested?.Invoke(this, EventArgs.Empty);

    private void Refresh()
    {
        var state = _coordinator.State;
        var isOnTv = state.ActiveMode == Mode.Tv;
        Message = HomeMessageFormatter.Of(state, _settings.Current);
        IsModeKnown = state.ActiveMode is not null;
        MainText = isOnTv ? Strings.HomeBackToPc : Strings.HomePlayOnTv;
        ReapplyText = isOnTv ? Strings.HomeReapplyTv : Strings.HomeReapplyPc;
        NotifyCommands();
    }

    private void NotifyCommands()
    {
        ToggleCommand.NotifyCanExecuteChanged();
        ReapplyCommand.NotifyCanExecuteChanged();
        SwitchToPcCommand.NotifyCanExecuteChanged();
        SwitchToTvCommand.NotifyCanExecuteChanged();
    }
}
