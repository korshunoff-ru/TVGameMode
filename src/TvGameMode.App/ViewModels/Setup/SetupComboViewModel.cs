using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Resources;
using TvGameMode.App.ViewModels.Dashboard;
using TvGameMode.App.ViewModels.Shell;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Input;

namespace TvGameMode.App.ViewModels.Setup;

public sealed partial class SetupComboViewModel : ObservableObject
{
    private readonly ComboRecordingController _recording;
    private readonly GamepadIndicatorViewModel _gamepad;
    private bool _isActive;
    private bool _keepsSaved;

    public SetupComboViewModel(ComboRecordingController recording, GamepadIndicatorViewModel gamepad, IUiContext ui)
    {
        _recording = recording;
        _gamepad = gamepad;
        recording.Changed += (_, _) => ui.Post(Refresh);
        gamepad.PropertyChanged += (_, _) => Resume();
    }

    public IReadOnlyList<string> Buttons => ComboFormatter.Slots(Combo);

    public bool IsReady => Combo.IsAssigned;

    public bool IsUnavailable => !_gamepad.IsConnected;

    public string HintText =>
        this switch
        {
            { IsUnavailable: true } => Strings.ComboNoGamepad,
            { IsReady: false } => Strings.WizardComboExample,
            _ => string.Format(CultureInfo.CurrentCulture, Strings.WizardComboHold, _recording.HoldTime.TotalSeconds),
        };

    private Combo Combo => _keepsSaved && !HasPressed ? _recording.Saved : _recording.Recorded;

    private bool HasPressed => _recording.Recorded.ButtonCount > 0;

    public void Enter()
    {
        _isActive = true;
        _keepsSaved = _recording.Saved.IsAssigned;
        Resume();
    }

    public void Leave()
    {
        _isActive = false;
        if (_recording.Recorded.IsAssigned)
            _recording.Commit();
        else
            _recording.Cancel();
    }

    public void Refresh() => OnPropertyChanged(string.Empty);

    [RelayCommand]
    private void Clear()
    {
        _keepsSaved = false;
        _recording.Clear();
        Refresh();
    }

    private void Resume()
    {
        if (_isActive && _gamepad.IsConnected && !_recording.IsRecording)
            _recording.Start(ComboRecordingMode.Unlimited);

        Refresh();
    }
}
