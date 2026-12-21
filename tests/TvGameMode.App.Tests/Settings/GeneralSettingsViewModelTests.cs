using TvGameMode.App.Resources;
using TvGameMode.App.Tests.Support;
using TvGameMode.App.ViewModels.Common;
using TvGameMode.App.ViewModels.Settings;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Gamepad;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Validation;

namespace TvGameMode.App.Tests.Settings;

public sealed class GeneralSettingsViewModelTests : IDisposable
{
    private readonly ShellFixture _fixture = new();

    public GeneralSettingsViewModelTests() => _fixture.Pages.OpenSettings(null);

    public void Dispose() => _fixture.Dispose();

    [Fact]
    public void Start_minimized_is_blocked_without_autostart_but_keeps_its_value()
    {
        _fixture.General.StartMinimized = true;

        _fixture.General.Autostart = false;

        _fixture.General.StartMinimizedDisabledReason.ShouldBe(Strings.RequiresAutostart);
        _fixture.General.StartMinimized.ShouldBeTrue();

        _fixture.General.Autostart = true;
        _fixture.General.StartMinimizedDisabledReason.ShouldBeNull();
    }

    [Fact]
    public void Turning_the_tray_icon_off_forces_close_to_tray_off_with_a_reason()
    {
        _fixture.General.CloseToTray.ShouldBeTrue();

        _fixture.General.TrayIcon = false;

        _fixture.General.CloseToTray.ShouldBeFalse();
        _fixture.General.CloseToTrayDisabledReason.ShouldBe(Strings.RequiresTrayIcon);
    }

    [Fact]
    public void Turning_the_tray_icon_back_on_does_not_bring_close_to_tray_back()
    {
        _fixture.General.TrayIcon = false;

        _fixture.General.TrayIcon = true;

        _fixture.General.CloseToTray.ShouldBeFalse();
        _fixture.General.CloseToTrayDisabledReason.ShouldBeNull();
    }

    [Fact]
    public void Close_to_tray_cannot_be_enabled_while_the_tray_icon_is_off()
    {
        _fixture.General.TrayIcon = false;

        _fixture.General.CloseToTray = true;

        _fixture.General.CloseToTray.ShouldBeFalse();
    }

    [Fact]
    public async Task Inconsistent_stored_values_are_corrected_when_settings_open_and_saved()
    {
        await _fixture.Coordinator.Store.UpdateAsync(
            settings => settings with { App = settings.App with { TrayIcon = false, CloseToTray = true } },
            CancellationToken.None);

        _fixture.Settings.CancelCommand.Execute(null);
        _fixture.Pages.OpenSettings(null);
        await _fixture.Settings.SaveCommand.ExecuteAsync(null);

        _fixture.General.CloseToTray.ShouldBeFalse();
        _fixture.Coordinator.Store.Current.App.CloseToTray.ShouldBeFalse();
    }

    [Fact]
    public void Hold_time_is_stored_in_seconds()
    {
        _fixture.General.HoldTimeSeconds = 1.2;

        _fixture.Session.Current.App.HoldTime.ShouldBe(TimeSpan.FromSeconds(1.2));
    }

    [Fact]
    public void Notification_and_steam_toggles_edit_the_draft()
    {
        _fixture.General.Notifications = false;
        _fixture.General.StartSteamIfClosed = false;
        _fixture.General.BigPicture = false;
        _fixture.General.CloseBigPictureOnPc = true;

        _fixture.Session.Current.App.Notifications.ShouldBeFalse();
        _fixture.Session.Current.Steam.ShouldBe(new SteamSettings { StartIfClosed = false, BigPicture = false, CloseBigPictureOnPc = true });
    }

    [Fact]
    public void Browse_puts_the_chosen_file_into_the_path_field()
    {
        _fixture.Picker.Result = @"C:\Steam\steam.exe";

        _fixture.General.BrowseCommand.Execute(null);

        _fixture.General.SteamPath.ShouldBe(@"C:\Steam\steam.exe");
    }

    [Fact]
    public void Cancelled_browse_keeps_the_path()
    {
        _fixture.General.SteamPath = @"C:\Steam\steam.exe";
        _fixture.Picker.Result = null;

        _fixture.General.BrowseCommand.Execute(null);

        _fixture.General.SteamPath.ShouldBe(@"C:\Steam\steam.exe");
    }

    [Fact]
    public async Task Wrong_steam_path_shows_an_error_that_disappears_when_the_user_edits_the_field()
    {
        _fixture.General.SteamPath = @"C:\Games\game.exe";
        await _fixture.Settings.SaveCommand.ExecuteAsync(null);
        _fixture.General.SteamPathError.ShouldBe(Strings.ErrorSteamPath);

        _fixture.General.SteamPath = @"C:\Steam\steam.exe";

        _fixture.General.SteamPathError.ShouldBeNull();
    }

    [Fact]
    public async Task Missing_steam_executable_is_an_error_and_an_empty_path_is_saved_as_null()
    {
        _fixture.General.SteamPath = @"C:\Missing\steam.exe";
        await _fixture.Settings.SaveCommand.ExecuteAsync(null);
        _fixture.General.SteamPathError.ShouldBe(Strings.ErrorSteamPath);

        _fixture.General.SteamPath = "   ";
        await _fixture.Settings.SaveCommand.ExecuteAsync(null);

        _fixture.Coordinator.Store.Current.Steam.Path.ShouldBeNull();
    }

    [Fact]
    public async Task Existing_steam_executable_is_saved_trimmed()
    {
        _fixture.General.SteamPath = @"  C:\Steam\steam.exe ";

        await _fixture.Settings.SaveCommand.ExecuteAsync(null);

        _fixture.Coordinator.Store.Current.Steam.Path.ShouldBe(@"C:\Steam\steam.exe");
    }

    [Fact]
    public void Gamepad_list_offers_any_and_connected_controllers()
    {
        _fixture.Gamepad.Connect(_fixture.Pad);

        var options = _fixture.General.GamepadOptions;

        options.Select(option => option.Name).ShouldBe([Strings.GamepadAny, _fixture.Pad.Name]);
        options.All(option => option.Status == DeviceStatus.Online).ShouldBeTrue();
    }

    [Fact]
    public void Choosing_a_controller_stores_its_guid_and_choosing_any_clears_it()
    {
        _fixture.Gamepad.Connect(_fixture.Pad);

        _fixture.General.GamepadId = _fixture.Pad.Id.ToString();
        _fixture.Session.Current.App.Gamepad.DeviceId.ShouldBe(_fixture.Pad.Id);

        _fixture.General.GamepadId = "any";
        _fixture.Session.Current.App.Gamepad.IsAny.ShouldBeTrue();
    }

    [Fact]
    public void Saved_controller_that_is_not_connected_is_listed_as_offline()
    {
        var missing = Guid.NewGuid();
        _fixture.Session.Update(settings => settings with { App = settings.App with { Gamepad = new GamepadSelection(missing) } });

        var option = _fixture.General.GamepadOptions.Single(candidate => candidate.Id == missing.ToString());

        option.Status.ShouldBe(DeviceStatus.Offline);
    }

    [Fact]
    public void Connecting_a_controller_updates_the_list()
    {
        _fixture.General.GamepadOptions.Count.ShouldBe(1);

        _fixture.Gamepad.Connect(new GamepadDevice(Guid.NewGuid(), "DualSense", 0x054C, 0x0CE6));

        _fixture.General.GamepadOptions.Count.ShouldBe(2);
    }

    [Fact]
    public async Task Steam_path_error_is_attributed_to_the_general_tab()
    {
        _fixture.General.SteamPath = @"C:\Games\game.exe";
        _fixture.Settings.SelectedPage = SettingsPage.ScreensAndAudio;

        await _fixture.Settings.SaveCommand.ExecuteAsync(null);

        _fixture.Session.Issues.Single().Field.ShouldBe(SettingsField.SteamPath);
        _fixture.Settings.SelectedPage.ShouldBe(SettingsPage.General);
    }
}
