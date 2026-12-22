using TvGameMode.App.Resources;
using TvGameMode.App.Services;
using TvGameMode.App.Tests.Support;
using TvGameMode.App.ViewModels.Common;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Gamepad;
using TvGameMode.Core.Settings;

namespace TvGameMode.App.Tests.Settings;

public sealed class AppPageViewModelTests : IDisposable
{
    private readonly ShellFixture _fixture = new();

    public AppPageViewModelTests() => _fixture.Pages.OpenSettings(null);

    public void Dispose() => _fixture.Dispose();

    [Fact]
    public void Start_minimized_is_blocked_without_autostart_but_keeps_its_value()
    {
        _fixture.AppPage.StartMinimized = true;

        _fixture.AppPage.Autostart = false;

        _fixture.AppPage.StartMinimizedDisabledReason.ShouldBe(Strings.RequiresAutostart);
        _fixture.AppPage.StartMinimized.ShouldBeTrue();

        _fixture.AppPage.Autostart = true;
        _fixture.AppPage.StartMinimizedDisabledReason.ShouldBeNull();
    }

    [Fact]
    public void Turning_the_tray_icon_off_forces_close_to_tray_off_with_a_reason()
    {
        _fixture.AppPage.CloseToTray.ShouldBeTrue();

        _fixture.AppPage.TrayIcon = false;

        _fixture.AppPage.CloseToTray.ShouldBeFalse();
        _fixture.AppPage.CloseToTrayDisabledReason.ShouldBe(Strings.RequiresTrayIcon);
    }

    [Fact]
    public void Turning_the_tray_icon_back_on_does_not_bring_close_to_tray_back()
    {
        _fixture.AppPage.TrayIcon = false;

        _fixture.AppPage.TrayIcon = true;

        _fixture.AppPage.CloseToTray.ShouldBeFalse();
        _fixture.AppPage.CloseToTrayDisabledReason.ShouldBeNull();
    }

    [Fact]
    public void Close_to_tray_cannot_be_enabled_while_the_tray_icon_is_off()
    {
        _fixture.AppPage.TrayIcon = false;

        _fixture.AppPage.CloseToTray = true;

        _fixture.AppPage.CloseToTray.ShouldBeFalse();
    }

    [Fact]
    public void Hold_time_is_stored_in_seconds()
    {
        _fixture.AppPage.HoldTimeSeconds = 1.2;

        _fixture.Session.Current.App.HoldTime.ShouldBe(TimeSpan.FromSeconds(1.2));
    }

    [Fact]
    public void Browse_puts_the_chosen_file_into_the_path_field()
    {
        _fixture.Picker.Result = @"C:\Steam\steam.exe";

        _fixture.AppPage.BrowseCommand.Execute(null);

        _fixture.AppPage.SteamPath.ShouldBe(@"C:\Steam\steam.exe");
    }

    [Fact]
    public void Cancelled_browse_keeps_the_path()
    {
        _fixture.AppPage.SteamPath = @"C:\Steam\steam.exe";
        _fixture.Picker.Result = null;

        _fixture.AppPage.BrowseCommand.Execute(null);

        _fixture.AppPage.SteamPath.ShouldBe(@"C:\Steam\steam.exe");
    }

    [Fact]
    public void Wrong_steam_path_shows_an_error_that_disappears_when_the_user_corrects_it()
    {
        _fixture.AppPage.SteamPath = @"C:\Games\game.exe";
        _fixture.AppPage.SteamPathError.ShouldBe(Strings.ErrorSteamPath);

        _fixture.AppPage.SteamPath = @"C:\Steam\steam.exe";

        _fixture.AppPage.SteamPathError.ShouldBeNull();
    }

    [Fact]
    public void Missing_steam_executable_is_an_error_and_an_empty_path_is_saved_as_null()
    {
        _fixture.AppPage.SteamPath = @"C:\Missing\steam.exe";
        _fixture.AppPage.SteamPathError.ShouldBe(Strings.ErrorSteamPath);

        _fixture.AppPage.SteamPath = "   ";

        _fixture.Coordinator.Store.Current.Steam.Path.ShouldBeNull();
    }

    [Fact]
    public void Existing_steam_executable_is_saved_trimmed()
    {
        _fixture.AppPage.SteamPath = @"  C:\Steam\steam.exe ";


        _fixture.Coordinator.Store.Current.Steam.Path.ShouldBe(@"C:\Steam\steam.exe");
    }

    [Fact]
    public void Gamepad_list_offers_any_and_connected_controllers()
    {
        _fixture.Gamepad.Connect(_fixture.Pad);

        var options = _fixture.AppPage.GamepadOptions;

        options.Select(option => option.Name).ShouldBe([Strings.GamepadAny, _fixture.Pad.Name]);
        options.All(option => option.Status == DeviceStatus.Online).ShouldBeTrue();
    }

    [Fact]
    public void Choosing_a_controller_stores_its_guid_and_choosing_any_clears_it()
    {
        _fixture.Gamepad.Connect(_fixture.Pad);

        _fixture.AppPage.GamepadId = _fixture.Pad.Id.ToString();
        _fixture.Session.Current.App.Gamepad.DeviceId.ShouldBe(_fixture.Pad.Id);

        _fixture.AppPage.GamepadId = "any";
        _fixture.Session.Current.App.Gamepad.IsAny.ShouldBeTrue();
    }

    [Fact]
    public void Saved_controller_that_is_not_connected_is_listed_as_offline()
    {
        var missing = Guid.NewGuid();
        _fixture.Session.Update(settings => settings with { App = settings.App with { Gamepad = new GamepadSelection(missing) } });

        var option = _fixture.AppPage.GamepadOptions.Single(candidate => candidate.Id == missing.ToString());

        option.Status.ShouldBe(DeviceStatus.Offline);
    }

    [Fact]
    public void Connecting_a_controller_updates_the_list()
    {
        _fixture.AppPage.GamepadOptions.Count.ShouldBe(1);

        _fixture.Gamepad.Connect(new GamepadDevice(Guid.NewGuid(), "DualSense", 0x054C, 0x0CE6));

        _fixture.AppPage.GamepadOptions.Count.ShouldBe(2);
    }

    [Fact]
    public async Task Inconsistent_stored_values_are_shown_corrected()
    {
        await _fixture.Coordinator.Store.UpdateAsync(
            settings => settings with { App = settings.App with { TrayIcon = false, CloseToTray = true } },
            CancellationToken.None);

        _fixture.AppPage.CloseToTray.ShouldBeFalse();
    }

    [Fact]
    public void Wrong_steam_path_stays_in_the_field_and_is_not_stored()
    {
        _fixture.AppPage.SteamPath = @"C:\Games\game.exe";

        _fixture.AppPage.SteamPath.ShouldBe(@"C:\Games\game.exe");
        _fixture.Coordinator.Store.Current.Steam.Path.ShouldBeNull();
    }

    [Fact]
    public void Project_button_opens_the_repository()
    {
        _fixture.AppPage.About.OpenProjectCommand.Execute(null);

        _fixture.Links.Opened.ShouldBe([AppInfo.ProjectAddress]);
    }
}
