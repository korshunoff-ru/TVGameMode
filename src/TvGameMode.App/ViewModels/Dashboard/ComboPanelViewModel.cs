using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Localization;
using TvGameMode.App.Resources;
using TvGameMode.App.ViewModels.Shell;
using TvGameMode.App.ViewModels.Toasts;
using TvGameMode.Core.Coordination;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Input;

namespace TvGameMode.App.ViewModels.Dashboard;

public sealed partial class ComboPanelViewModel : ObservableObject, ILanguageAware
{
    private readonly ComboRecordingController _controller;
    private readonly ModeCoordinator _coordinator;
    private readonly GamepadIndicatorViewModel _gamepad;
    private readonly IToastService _toasts;
    private readonly IUiContext _ui;

    [ObservableProperty]
    private IReadOnlyList<string> _buttons = [];

    [ObservableProperty]
    private bool _isRecording;

    [ObservableProperty]
    private bool _canFinish;

    [ObservableProperty]
    private string _hintText = string.Empty;

    [ObservableProperty]
    private bool _isUnavailable;

    public ComboPanelViewModel(ComboRecordingController controller, ModeCoordinator coordinator, GamepadIndicatorViewModel gamepad, IToastService toasts, IUiContext ui)
    {
        _controller = controller;
        _coordinator = coordinator;
        _gamepad = gamepad;
        _toasts = toasts;
        _ui = ui;
        controller.Changed += (_, _) => _ui.Post(Refresh);
        controller.Finished += (_, outcome) => _ui.Post(() => OnFinished(outcome));
        gamepad.PropertyChanged += (_, _) => Refresh();
        coordinator.StateChanged += (_, _) => _ui.Post(Refresh);
        Refresh();
    }

    private bool CanRecord => _gamepad.IsConnected && !IsRecording && !_coordinator.State.IsSwitching;

    [RelayCommand(CanExecute = nameof(CanRecord))]
    private void Record()
    {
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
        Buttons = IsRecording ? WithEmptySlots(ComboFormatter.Names(combo)) : ComboFormatter.Names(combo);
        CanFinish = IsRecording && combo.IsAssigned;
        IsUnavailable = !IsRecording && !_gamepad.IsConnected;
        HintText = DescribeHint(combo);
        RecordCommand.NotifyCanExecuteChanged();
        DoneCommand.NotifyCanExecuteChanged();
    }

    private static IReadOnlyList<string> WithEmptySlots(IReadOnlyList<string> names) =>
        [.. names, .. Enumerable.Repeat(string.Empty, Math.Max(0, Combo.MaxButtons - names.Count))];

    private string DescribeHint(Combo combo)
    {
        if (IsRecording)
            return Strings.ComboRecordingHint;

        if (IsUnavailable)
            return Strings.ComboNoGamepad;

        return combo.IsAssigned
            ? string.Format(CultureInfo.CurrentCulture, Strings.ComboHoldHint, _controller.HoldTime.TotalSeconds)
            : Strings.ComboNotAssigned;
    }

    private void OnFinished(ComboRecordingOutcome outcome)
    {
        Refresh();
        var message = outcome switch
        {
            ComboRecordingOutcome.TimedOut => new ToastMessage(ToastKind.Warning, Strings.ToastRecordingCancelledTitle, Strings.ToastRecordingTimeout),
            ComboRecordingOutcome.GamepadLost => new ToastMessage(ToastKind.Warning, Strings.ToastRecordingCancelledTitle, Strings.ToastRecordingGamepadLost),
            _ => null,
        };
        if (message is not null)
            _toasts.Show(message);
    }
}
