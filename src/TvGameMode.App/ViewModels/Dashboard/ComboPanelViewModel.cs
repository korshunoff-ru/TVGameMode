using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Localization;
using TvGameMode.App.Resources;
using TvGameMode.App.ViewModels.Toasts;
using TvGameMode.Core.Coordination;
using TvGameMode.Core.Input;

namespace TvGameMode.App.ViewModels.Dashboard;

public sealed partial class ComboPanelViewModel : ObservableObject, ILanguageAware
{
    private readonly ComboRecordingController _controller;
    private readonly ModeCoordinator _coordinator;
    private readonly IToastService _toasts;
    private readonly IUiContext _ui;

    [ObservableProperty]
    private IReadOnlyList<string> _buttons = [];

    [ObservableProperty]
    private bool _isRecording;

    [ObservableProperty]
    private bool _canFinish;

    [ObservableProperty]
    private string _emptyText = Strings.ComboNotAssigned;

    public ComboPanelViewModel(ComboRecordingController controller, ModeCoordinator coordinator, IToastService toasts, IUiContext ui)
    {
        _controller = controller;
        _coordinator = coordinator;
        _toasts = toasts;
        _ui = ui;
        controller.Changed += (_, _) => _ui.Post(Refresh);
        controller.Finished += (_, outcome) => _ui.Post(() => OnFinished(outcome));
        coordinator.StateChanged += (_, _) => _ui.Post(Refresh);
        Refresh();
    }

    private bool CanRecord => !IsRecording && !_coordinator.State.IsSwitching;

    [RelayCommand(CanExecute = nameof(CanRecord))]
    private void Record()
    {
        if (!_controller.HasGamepad)
        {
            _toasts.Show(new ToastMessage(ToastKind.Warning, Strings.ToastNoGamepadTitle, Strings.ToastNoGamepadBody));
            return;
        }

        _controller.Start();
        Refresh();
    }

    [RelayCommand]
    private void Clear() => _controller.Clear();

    [RelayCommand]
    private void Cancel() => _controller.Cancel();

    [RelayCommand(CanExecute = nameof(CanFinish))]
    private void Done() => _controller.Commit();

    public void OnLanguageChanged() => Refresh();

    private void Refresh()
    {
        IsRecording = _controller.IsRecording;
        var combo = IsRecording ? _controller.Recorded : _controller.Saved;
        Buttons = ComboFormatter.Names(combo);
        CanFinish = IsRecording && combo.IsAssigned;
        EmptyText = IsRecording ? Strings.ComboWaiting : Strings.ComboNotAssigned;
        RecordCommand.NotifyCanExecuteChanged();
        DoneCommand.NotifyCanExecuteChanged();
    }

    private void OnFinished(ComboRecordingOutcome outcome)
    {
        Refresh();
        var message = outcome switch
        {
            ComboRecordingOutcome.Saved => new ToastMessage(ToastKind.Success, Strings.ToastComboSavedTitle, ComboFormatter.Text(_controller.Saved)),
            ComboRecordingOutcome.TimedOut => new ToastMessage(ToastKind.Warning, Strings.ToastRecordingCancelledTitle, Strings.ToastRecordingTimeout),
            ComboRecordingOutcome.GamepadLost => new ToastMessage(ToastKind.Warning, Strings.ToastRecordingCancelledTitle, Strings.ToastRecordingGamepadLost),
            _ => null,
        };
        if (message is not null)
            _toasts.Show(message);
    }
}
