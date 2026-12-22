using TvGameMode.App.Resources;
using TvGameMode.App.Tests.Support;
using TvGameMode.App.ViewModels.Settings;
using TvGameMode.App.ViewModels.Setup;
using TvGameMode.App.ViewModels.SmartTv;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Setup;
using TvGameMode.Core.Tests.Support;
using TvGameMode.Core.Tv;

namespace TvGameMode.App.Tests.Setup;

public sealed class SetupWizardViewModelTests : IDisposable
{
    private const GamepadButtons Pressed = GamepadButtons.X | GamepadButtons.Y;

    private readonly ShellFixture _fixture = new();

    public void Dispose() => _fixture.Dispose();

    private SetupWizardViewModel Wizard => _fixture.Pages.Wizard;

    private AppSettings Stored => _fixture.Coordinator.Store.Current;

    [Fact]
    public async Task Empty_config_opens_the_wizard_on_the_first_step()
    {
        await StartCleanAsync();

        _fixture.Pages.IsWizardOpen.ShouldBeTrue();
        Wizard.Step.ShouldBe(SetupStep.Method);
        Wizard.StepText.ShouldBe("Шаг 1 из 4");
        Wizard.CanGoBack.ShouldBeFalse();
    }

    [Fact]
    public async Task Welcome_screen_comes_before_the_first_step()
    {
        await StartCleanAsync(skipWelcome: false);
        Wizard.IsWelcome.ShouldBeTrue();

        Wizard.StartCommand.Execute(null);

        Wizard.IsWelcome.ShouldBeFalse();
        Wizard.Step.ShouldBe(SetupStep.Method);
    }

    [Fact]
    public async Task Welcome_picture_moves_to_the_tv_and_back_until_the_start()
    {
        await StartCleanAsync(skipWelcome: false);
        Wizard.Welcome.Pc.IsLit.ShouldBeTrue();

        _fixture.Time.Advance(TimeSpan.FromSeconds(3));
        Wizard.Welcome.Tv.IsLit.ShouldBeTrue();
        Wizard.StartCommand.Execute(null);
        _fixture.Time.Advance(TimeSpan.FromSeconds(3));

        Wizard.Welcome.Tv.IsLit.ShouldBeTrue();
    }

    [Fact]
    public void Ready_config_opens_the_main_screen()
    {
        _fixture.Pages.IsHomeOpen.ShouldBeTrue();
    }

    [Fact]
    public async Task Hdmi_path_leads_to_a_working_setup_without_the_settings()
    {
        await StartCleanAsync();
        Next();
        ChooseDevices();
        Next();
        PressCombo();
        Next();
        Wizard.NextText.ShouldBe(Strings.WizardSkip);

        Next();
        Wizard.CompleteCommand.Execute(null);

        _fixture.Pages.IsHomeOpen.ShouldBeTrue();
        _fixture.Coordinator.Coordinator.State.IsConfigured.ShouldBeTrue();
        Stored.Combo.Buttons.ShouldBe(Pressed);
    }

    [Fact]
    public async Task Steam_link_path_has_no_screens_step()
    {
        await StartCleanAsync();
        Wizard.UseSteamLink = true;
        Next();
        Wizard.Step.ShouldBe(SetupStep.Connection);
        Wizard.NextText.ShouldBe(Strings.WizardConnectLater);
        Next();
        PressCombo();

        Next();
        Wizard.CompleteCommand.Execute(null);

        _fixture.Pages.IsHomeOpen.ShouldBeTrue();
        Stored.SmartTv.UseSteamLink.ShouldBeTrue();
        _fixture.Coordinator.Coordinator.State.IsConfigured.ShouldBeTrue();
    }

    [Fact]
    public async Task Last_step_leads_to_a_summary_of_the_setup()
    {
        await OpenComboStepAsync();
        PressCombo();

        Next();

        _fixture.Pages.IsWizardOpen.ShouldBeTrue();
        Wizard.IsFinish.ShouldBeTrue();
        Wizard.IsStep.ShouldBeFalse();
        Wizard.Finish.Buttons.ShouldBe(["X", "Y"]);
        Wizard.Finish.TvText.ShouldBe(Strings.FinishTvManual);
    }

    [Fact]
    public async Task Steam_link_can_be_chosen_in_the_settings_right_after_the_hdmi_setup()
    {
        await StartCleanAsync();
        Next();
        ChooseDevices();
        Next();
        PressCombo();
        Next();
        Next();
        Wizard.CompleteCommand.Execute(null);
        Wizard.NextCommand.CanExecuteChanged += (_, _) => Wizard.NextCommand.CanExecute(null);

        _fixture.PlayOnTv.UseSteamLink = true;

        Stored.SmartTv.UseSteamLink.ShouldBeTrue();
    }

    [Fact]
    public async Task Connection_step_starts_the_search_by_itself()
    {
        _fixture.Discovery.Discovered = [new DiscoveredTv("Mi TV", SettingsFactory.Ip("192.168.1.77"), "uuid", true)];
        await StartCleanAsync();
        Wizard.UseSteamLink = true;

        Next();

        Wizard.Connection.Stage.ShouldBe(TvConnectionStage.Found);
        Wizard.Connection.Discovery.Cards.ShouldHaveSingleItem();
    }

    [Fact]
    public async Task Screens_step_waits_until_everything_is_chosen()
    {
        _fixture.Coordinator.Switch.Display.Monitors = [];
        _fixture.RefreshDevices();
        await StartCleanAsync();

        Next();

        Wizard.NextCommand.CanExecute(null).ShouldBeFalse();
        Wizard.Screens.Title.ShouldBe(Strings.WizardScreensChooseTitle);
    }

    [Fact]
    public async Task Found_screens_are_filled_in_and_can_be_swapped()
    {
        await StartCleanAsync();
        Next();
        var found = Stored.Displays;
        found.Tv.ShouldNotBeNull();

        _fixture.Devices.SwapCommand.Execute(null);

        Stored.Displays.ShouldBe(new DisplayAssignment { Pc = found.Tv, Tv = found.Pc });
    }

    [Fact]
    public async Task Combo_step_needs_two_buttons_and_does_not_time_out()
    {
        await OpenComboStepAsync();
        _fixture.Gamepad.Connect(_fixture.Pad);
        _fixture.Time.Advance(TimeSpan.FromMinutes(5));
        Wizard.NextCommand.CanExecute(null).ShouldBeFalse();

        _fixture.Gamepad.Press(_fixture.Pad, Pressed);

        Wizard.NextCommand.CanExecute(null).ShouldBeTrue();
        _fixture.Toasts.Toasts.ShouldBeEmpty();
    }

    [Fact]
    public async Task Combo_step_survives_a_lost_gamepad()
    {
        await OpenComboStepAsync();
        _fixture.Gamepad.Connect(_fixture.Pad);
        _fixture.Gamepad.Disconnect(_fixture.Pad);
        Wizard.Combo.HintText.ShouldBe(Strings.ComboNoGamepad);

        PressCombo();

        Wizard.Combo.IsReady.ShouldBeTrue();
        _fixture.Toasts.Toasts.ShouldBeEmpty();
    }

    [Fact]
    public async Task Going_back_and_forth_keeps_the_choices()
    {
        await OpenComboStepAsync();
        PressCombo();

        Wizard.BackCommand.Execute(null);
        Wizard.NextCommand.Execute(null);

        Wizard.Step.ShouldBe(SetupStep.Combo);
        Wizard.Combo.Buttons.ShouldBe(["X", "Y", "", ""]);
        Wizard.NextCommand.CanExecute(null).ShouldBeTrue();
    }

    [Fact]
    public async Task Settings_stay_closed_during_the_wizard()
    {
        await StartCleanAsync();

        _fixture.Window.OpenSettings(SettingsPage.App);

        _fixture.Pages.IsWizardOpen.ShouldBeTrue();
        _fixture.Header.IsSettingsAvailable.ShouldBeFalse();
    }

    private void Next()
    {
        Wizard.NextCommand.CanExecute(null).ShouldBeTrue();
        Wizard.NextCommand.Execute(null);
    }

    private void ChooseDevices()
    {
        _fixture.Devices.PcMonitorId = "pc-monitor";
        _fixture.Devices.TvMonitorId = "tv-monitor";
        _fixture.Devices.PcProfile.AudioId = "pc-audio";
        _fixture.Devices.TvProfile.AudioId = "tv-audio";
    }

    private void PressCombo()
    {
        _fixture.Gamepad.Connect(_fixture.Pad);
        _fixture.Gamepad.Press(_fixture.Pad, Pressed);
    }

    private async Task OpenComboStepAsync()
    {
        await StartCleanAsync();
        Wizard.UseSteamLink = true;
        Next();
        Next();
    }

    private async Task StartCleanAsync(bool skipWelcome = true)
    {
        await _fixture.Coordinator.Store.UpdateAsync(_ => new AppSettings(), CancellationToken.None);
        _fixture.Coordinator.Coordinator.RefreshConfiguration();
        if (skipWelcome)
            Wizard.StartCommand.Execute(null);
    }
}
