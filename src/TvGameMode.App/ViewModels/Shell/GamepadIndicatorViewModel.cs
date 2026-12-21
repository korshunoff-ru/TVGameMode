using CommunityToolkit.Mvvm.ComponentModel;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Resources;
using TvGameMode.Core.Gamepad;
using TvGameMode.Core.Ports;

namespace TvGameMode.App.ViewModels.Shell;

public sealed partial class GamepadIndicatorViewModel : ObservableObject
{
    private readonly IGamepadService _gamepad;
    private readonly ISettingsAccessor _settings;
    private readonly IUiContext _ui;
    private Guid? _lastActiveId;

    [ObservableProperty]
    private bool _isConnected;

    [ObservableProperty]
    private string _name = Strings.GamepadNotConnected;

    public GamepadIndicatorViewModel(IGamepadService gamepad, ISettingsAccessor settings, ISettingsChangeSource changes, IUiContext ui)
    {
        _gamepad = gamepad;
        _settings = settings;
        _ui = ui;
        _gamepad.DeviceConnected += OnDevicesChanged;
        _gamepad.DeviceDisconnected += OnDevicesChanged;
        _gamepad.StateChanged += OnStateChanged;
        changes.SettingsChanged += OnDevicesChanged;
        Refresh();
    }

    private void OnDevicesChanged(object? sender, object e) => _ui.Post(Refresh);

    private void OnStateChanged(object? sender, GamepadStateChange change)
    {
        if (change.Device.Id == _lastActiveId)
            return;

        _lastActiveId = change.Device.Id;
        _ui.Post(Refresh);
    }

    private void Refresh()
    {
        var devices = _gamepad.ListDevices();
        var shown = ChooseShown(devices);
        IsConnected = shown is not null;
        Name = shown is null ? Strings.GamepadNotConnected : NameWithExtras(shown, devices.Count);
    }

    private GamepadDevice? ChooseShown(IReadOnlyList<GamepadDevice> devices)
    {
        var selection = _settings.Current.App.Gamepad;
        if (!selection.IsAny)
            return devices.FirstOrDefault(device => device.Id == selection.DeviceId);

        return devices.FirstOrDefault(device => device.Id == _lastActiveId) ?? (devices.Count > 0 ? devices[0] : null);
    }

    private string NameWithExtras(GamepadDevice shown, int deviceCount) =>
        _settings.Current.App.Gamepad.IsAny && deviceCount > 1 ? $"{shown.Name} +{deviceCount - 1}" : shown.Name;
}
