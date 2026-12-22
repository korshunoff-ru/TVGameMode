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

public sealed class AppPageViewModel : ObservableObject, ILanguageAware
{
    private const string AnyGamepadId = "any";
    private const int ShortGuidLength = 8;

    private static readonly IReadOnlySet<SettingsField> SteamPathScope = new HashSet<SettingsField> { SettingsField.SteamPath };

    private readonly SettingsSession _session;
    private readonly IGamepadService _gamepad;
    private readonly IFilePicker _picker;
    private readonly string _installedSteamPath;
    private string _typedSteamPath = string.Empty;
    private IReadOnlyList<DeviceOption> _gamepadOptions = [];

    public AppPageViewModel(SettingsSession session, IGamepadService gamepad, IFilePicker picker, ISteamService steam, IUiContext ui, AboutViewModel about)
    {
        _session = session;
        About = about;
        _gamepad = gamepad;
        _picker = picker;
        _installedSteamPath = steam.FindExecutable() ?? string.Empty;
        BrowseCommand = new RelayCommand(BrowseForSteam);
        session.Changed += (_, _) => Refresh();
        gamepad.DeviceConnected += (_, _) => ui.Post(Refresh);
        gamepad.DeviceDisconnected += (_, _) => ui.Post(Refresh);
        Refresh();
    }

    public AboutViewModel About { get; }

    public RelayCommand BrowseCommand { get; }

    public void OnLanguageChanged() => Refresh();

    public IReadOnlyList<DeviceOption> GamepadOptions => _gamepadOptions;

    public string SteamPath
    {
        get => SteamPathError is null ? _session.Current.Steam.Path ?? _installedSteamPath : _typedSteamPath;
        set => SetSteamPath(value);
    }

    public string? SteamPathError => _session.ErrorOf(SettingsField.SteamPath);

    public bool AlsoSetCommunications
    {
        get => _session.Current.Audio.AlsoSetCommunications;
        set => _session.Update(settings => settings with { Audio = settings.Audio with { AlsoSetCommunications = value } });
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

    public bool AutoUpdate
    {
        get => Shell.AutoUpdate;
        set => EditShell(shell => shell with { AutoUpdate = value });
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

    private void SetSteamPath(string text)
    {
        _typedSteamPath = text;
        var path = string.IsNullOrWhiteSpace(text) ? null : text.Trim();
        if (_session.Check(WithSteamPath(_session.Current, path), SteamPathScope).Count == 0)
            _session.Update(settings => WithSteamPath(settings, path));
    }

    private static AppSettings WithSteamPath(AppSettings settings, string? path) =>
        settings with { Steam = settings.Steam with { Path = path } };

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
        options.AddRange(_gamepad.ListDevices().Select(device => new DeviceOption(device.Id.ToString(), device.Name, null, DeviceIcon.Gamepad, DeviceStatus.Online)));
        if (Shell.Gamepad.DeviceId is { } saved && options.All(option => option.Id != saved.ToString()))
            options.Add(new DeviceOption(saved.ToString(), UnknownName(saved), Strings.DeviceNotConnected, DeviceIcon.Gamepad, DeviceStatus.Offline));

        return options;
    }

    private static string UnknownName(Guid id) =>
        string.Format(CultureInfo.CurrentCulture, Strings.GamepadUnknownName, id.ToString()[..ShortGuidLength]);
}
