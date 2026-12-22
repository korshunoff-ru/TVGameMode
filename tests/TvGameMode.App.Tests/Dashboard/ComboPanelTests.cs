using System.Globalization;
using TvGameMode.App.Resources;
using TvGameMode.App.Tests.Support;
using TvGameMode.App.ViewModels.Toasts;
using TvGameMode.Core.Domain;

namespace TvGameMode.App.Tests.Dashboard;

public sealed class ComboPanelTests : IDisposable
{
    private static readonly GamepadButtons PreviousCombo = GamepadButtons.LB | GamepadButtons.RB | GamepadButtons.Start;

    private readonly ShellFixture _fixture = new();

    public ComboPanelTests() => _fixture.Gamepad.Connect(_fixture.Pad);

    public void Dispose() => _fixture.Dispose();

    [Fact]
    public void Record_starts_recording_with_the_done_button_disabled()
    {
        _fixture.Combo.RecordCommand.Execute(null);

        _fixture.Combo.IsRecording.ShouldBeTrue();
        _fixture.Combo.Buttons.ShouldBe(["", "", "", ""]);
        _fixture.Combo.HintText.ShouldBe(Strings.ComboRecordingHint);
        _fixture.Combo.DoneCommand.CanExecute(null).ShouldBeFalse();
    }

    [Fact]
    public void Pressed_buttons_appear_and_two_of_them_enable_done()
    {
        _fixture.Combo.RecordCommand.Execute(null);

        _fixture.Gamepad.Press(_fixture.Pad, GamepadButtons.X);
        _fixture.Combo.DoneCommand.CanExecute(null).ShouldBeFalse();
        _fixture.Gamepad.Press(_fixture.Pad, GamepadButtons.X | GamepadButtons.Y);

        _fixture.Combo.Buttons.ShouldBe(["X", "Y", "", ""]);
        _fixture.Combo.DoneCommand.CanExecute(null).ShouldBeTrue();
    }

    [Fact]
    public void Done_saves_the_new_combo_immediately_and_shows_it_in_the_line()
    {
        _fixture.Combo.RecordCommand.Execute(null);
        _fixture.Gamepad.Press(_fixture.Pad, GamepadButtons.X | GamepadButtons.Y);

        _fixture.Combo.DoneCommand.Execute(null);

        _fixture.Combo.IsRecording.ShouldBeFalse();
        _fixture.Combo.Buttons.ShouldBe(["X", "Y"]);
        _fixture.Coordinator.Store.Current.Combo.Buttons.ShouldBe(GamepadButtons.X | GamepadButtons.Y);
        _fixture.Toasts.Toasts.ShouldBeEmpty();
    }

    [Fact]
    public void Clear_empties_the_recorded_buttons_without_leaving_the_recording()
    {
        _fixture.Combo.RecordCommand.Execute(null);
        _fixture.Gamepad.Press(_fixture.Pad, GamepadButtons.X | GamepadButtons.Y);

        _fixture.Combo.ClearCommand.Execute(null);

        _fixture.Combo.IsRecording.ShouldBeTrue();
        _fixture.Combo.Buttons.ShouldBe(["", "", "", ""]);
    }

    [Fact]
    public void Cancel_restores_the_previous_combo_without_a_toast()
    {
        _fixture.Combo.RecordCommand.Execute(null);
        _fixture.Gamepad.Press(_fixture.Pad, GamepadButtons.X | GamepadButtons.Y);

        _fixture.Combo.CancelCommand.Execute(null);

        _fixture.Combo.IsRecording.ShouldBeFalse();
        _fixture.Combo.Buttons.ShouldBe(["LB", "RB", "Start"]);
        _fixture.Coordinator.Store.Current.Combo.Buttons.ShouldBe(PreviousCombo);
        _fixture.Toasts.Toasts.ShouldBeEmpty();
    }

    [Fact]
    public void Cancel_without_recording_does_nothing()
    {
        _fixture.Combo.CancelCommand.Execute(null);
        _fixture.Combo.RecordCommand.Execute(null);

        _fixture.Time.Advance(TimeSpan.FromSeconds(16));

        _fixture.Toasts.Toasts.Single().Kind.ShouldBe(ToastKind.Warning);
    }

    [Fact]
    public void Fifteen_seconds_without_presses_cancel_the_recording_with_a_warning()
    {
        _fixture.Combo.RecordCommand.Execute(null);

        _fixture.Time.Advance(TimeSpan.FromSeconds(16));

        _fixture.Combo.IsRecording.ShouldBeFalse();
        _fixture.Toasts.Toasts.Single().Title.ShouldBe(Strings.ToastRecordingCancelledTitle);
    }

    [Fact]
    public void Without_a_gamepad_the_line_says_so_and_recording_is_unavailable()
    {
        _fixture.Gamepad.Disconnect(_fixture.Pad);

        _fixture.Combo.IsUnavailable.ShouldBeTrue();
        _fixture.Combo.HintText.ShouldBe(Strings.ComboNoGamepad);
        _fixture.Combo.Buttons.ShouldBe(["LB", "RB", "Start"]);
        _fixture.Combo.RecordCommand.CanExecute(null).ShouldBeFalse();
    }

    [Fact]
    public void Connected_gamepad_shows_the_real_hold_time()
    {
        _fixture.Combo.IsUnavailable.ShouldBeFalse();
        _fixture.Combo.HintText.ShouldBe(string.Format(CultureInfo.CurrentCulture, Strings.ComboHoldHint, 0.5));
        _fixture.Combo.RecordCommand.CanExecute(null).ShouldBeTrue();
    }

    [Fact]
    public void Disconnecting_the_gamepad_during_recording_cancels_it()
    {
        _fixture.Combo.RecordCommand.Execute(null);

        _fixture.Gamepad.Disconnect(_fixture.Pad);

        _fixture.Combo.IsRecording.ShouldBeFalse();
        _fixture.Toasts.Toasts.Single().Body.ShouldBe(Strings.ToastRecordingGamepadLost);
    }

    [Fact]
    public void Old_combo_does_not_switch_the_mode_while_recording()
    {
        _fixture.Combo.RecordCommand.Execute(null);

        _fixture.Gamepad.Press(_fixture.Pad, PreviousCombo);
        _fixture.Time.Advance(TimeSpan.FromSeconds(1));

        _fixture.Coordinator.Switch.Display.Applied.ShouldBeEmpty();
    }
}
