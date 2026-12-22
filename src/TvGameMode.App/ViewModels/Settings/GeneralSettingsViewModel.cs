using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Localization;
using TvGameMode.App.Resources;
using TvGameMode.App.ViewModels.Common;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Validation;

namespace TvGameMode.App.ViewModels.Settings;

public sealed class GeneralSettingsViewModel : ObservableObject, ILanguageAware
{
    private const string AnyGamepadId = "any";
    private const int ShortGuidLength = 8;

    private readonly SettingsDraftSession _session;
    private readonly IGamepadService _gamepad;
    private readonly IFilePicker _picker;
    private IReadOnlyList<DeviceOption> _gamepadOptions = [];

    public GeneralSettingsViewModel(SettingsDraftSession session, IGamepadService gamepad, IFilePicker picker, IUiContext ui)
    {
        _session = session;
        _gamepad = gamepad;
        _picker = picker;
        BrowseCommand = new RelayCommand(BrowseForSteam);
        session.Changed += (_, _) => Refresh();
        gamepad.DeviceConnected += (_, _) => ui.Post(Refresh);
        gamepad.DeviceDisconnected += (_, _) => ui.Post(Refresh);
        Refresh();
    }

    public RelayCommand BrowseCommand { get; }

    public void OnLanguageChanged() => Refresh();

    public IReadOnlyList<DeviceOption> GamepadOptions => _gamepadOptions;

    public string SteamPath
    {
        get => _session.Current.Steam.Path ?? string.Empty;
        set => EditSteam(steam => steam with { Path = value });
    }

    public string? SteamPathError => _session.ErrorOf(SettingsField.SteamPath);

    public bool StartSteamIfClosed
    {
        get => _session.Current.Steam.StartIfClosed;
        set => EditSteam(steam => steam with { StartIfClosed = value });
    }

    public bool BigPicture
    {
        get => _session.Current.Steam.BigPicture;
        set => EditSteam(steam => steam with { BigPicture = value });
    }

    public bool IsBigPictureUsed => !_session.Current.SmartTv.IsStreaming;

    public string? BigPictureDisabledReason => IsBigPictureUsed ? null : Strings.UnusedWithSteamLink;

    public bool CloseBigPictureOnPc
    {
        get => _session.Current.Steam.CloseBigPictureOnPc;
        set => EditSteam(steam => steam with { CloseBigPictureOnPc = value });
    }

    public bool Autostart
    {
        get => Shell.Autostart;
        set => EditShell(shell => shell with { Autostart = value });
    }

    public bool StartMinimized
    {
        get => Shell.StartMinimized;
        set => EditShell(shell => shell with { StartMinimized = value });
    }

    public string? StartMinimizedDisabledReason => Autostart ? null : Strings.RequiresAutostart;

    public bool TrayIcon
    {
        get => Shell.TrayIcon;
        set => EditShell(shell => shell with { TrayIcon = value });
    }

    public bool CloseToTray
    {
        get => Shell.CloseToTray;
        set => EditShell(shell => shell with { CloseToTray = value });
    }

    public string? CloseToTrayDisabledReason => TrayIcon ? null : Strings.RequiresTrayIcon;

    public bool Notifications
    {
        get => Shell.Notifications;
        set => EditShell(shell => shell with { Notifications = value });
    }

    public double HoldTimeSeconds
    {
        get => Shell.HoldTime.TotalSeconds;
        set => EditShell(shell => shell with { HoldTime = TimeSpan.FromSeconds(value) });
    }

    public string? GamepadId
    {
        get => Shell.Gamepad.DeviceId?.ToString() ?? AnyGamepadId;
        set => EditShell(shell => shell with { Gamepad = SelectionOf(value, shell.Gamepad) });
    }

    private ShellSettings Shell => _session.Current.App;

    private static GamepadSelection SelectionOf(string? id, GamepadSelection fallback) =>
        id switch
        {
            AnyGamepadId => GamepadSelection.Any,
            _ when Guid.TryParse(id, out var guid) => new GamepadSelection(guid),
            _ => fallback,
        };

    private void BrowseForSteam()
    {
        if (_picker.PickSteamExecutable(_session.Current.Steam.Path) is { } path)
            SteamPath = path;
    }

    private void EditSteam(Func<SteamSettings, SteamSettings> change)
    {
        _session.ClearIssue(SettingsField.SteamPath);
        _session.Update(settings => settings with { Steam = change(settings.Steam) });
    }

    private void EditShell(Func<ShellSettings, ShellSettings> change) =>
        _session.Update(settings => settings with { App = change(settings.App) });

    private void Refresh()
    {
        var options = BuildGamepadOptions();
        if (!options.SequenceEqual(_gamepadOptions))
            _gamepadOptions = options;

        OnPropertyChanged(string.Empty);
    }

    private List<DeviceOption> BuildGamepadOptions()
    {
        List<DeviceOption> options = [new(AnyGamepadId, Strings.GamepadAny, Strings.GamepadAnyDescription, DeviceIcon.Gamepad, DeviceStatus.Online)];
        options.AddRange(_gamepad.ListDevices().Select(device => new DeviceOption(device.Id.ToString(), device.Name, device.Id.ToString(), DeviceIcon.Gamepad, DeviceStatus.Online)));
        if (Shell.Gamepad.DeviceId is { } saved && options.All(option => option.Id != saved.ToString()))
            options.Add(new DeviceOption(saved.ToString(), UnknownName(saved), Strings.DeviceNotConnected, DeviceIcon.Gamepad, DeviceStatus.Offline));

        return options;
    }

    private static string UnknownName(Guid id) =>
        string.Format(CultureInfo.CurrentCulture, Strings.GamepadUnknownName, id.ToString()[..ShortGuidLength]);
}
