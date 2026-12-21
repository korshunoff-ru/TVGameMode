using Microsoft.Extensions.Time.Testing;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Gamepad;
using TvGameMode.Core.Input;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Tests.Support;
using TvGameMode.Core.Tests.Support.Fakes;

namespace TvGameMode.Core.Tests.Input;

public sealed class ComboDetectorTests : IDisposable
{
    private const GamepadButtons Chord = GamepadButtons.LB | GamepadButtons.RB | GamepadButtons.Start;

    private readonly FakeTimeProvider _time = new();
    private readonly FakeGamepadService _gamepad = new();
    private readonly FakeSettingsAccessor _settings = new(SettingsFactory.Configured());
    private readonly GamepadDevice _pad = new(Guid.NewGuid(), "Xbox", 0x045E, 0x0B12);
    private readonly ComboDetector _detector;
    private int _triggers;

    public ComboDetectorTests()
    {
        _gamepad.Connect(_pad);
        _detector = new ComboDetector(_gamepad, _settings, _time);
        _detector.ComboTriggered += (_, _) => _triggers++;
    }

    public void Dispose() => _detector.Dispose();

    [Fact]
    public void Short_press_does_not_trigger()
    {
        _gamepad.Press(_pad, Chord);
        _time.Advance(TimeSpan.FromSeconds(0.4));
        _gamepad.Press(_pad, GamepadButtons.None);
        _time.Advance(TimeSpan.FromSeconds(1));

        _triggers.ShouldBe(0);
    }

    [Fact]
    public void Holding_the_chord_triggers_once_after_hold_time()
    {
        _gamepad.Press(_pad, Chord);
        _time.Advance(TimeSpan.FromSeconds(0.49));
        _triggers.ShouldBe(0);
        _time.Advance(TimeSpan.FromSeconds(0.01));

        _triggers.ShouldBe(1);
    }

    [Fact]
    public void Holding_longer_does_not_trigger_again_until_all_buttons_are_released()
    {
        _gamepad.Press(_pad, Chord);
        _time.Advance(TimeSpan.FromSeconds(5));
        _gamepad.Press(_pad, GamepadButtons.LB);
        _gamepad.Press(_pad, Chord);
        _time.Advance(TimeSpan.FromSeconds(5));

        _triggers.ShouldBe(1);
    }

    [Fact]
    public void Chord_triggers_again_after_every_button_was_released()
    {
        _gamepad.Press(_pad, Chord);
        _time.Advance(TimeSpan.FromSeconds(0.5));
        _gamepad.Press(_pad, GamepadButtons.None);
        _gamepad.Press(_pad, Chord);
        _time.Advance(TimeSpan.FromSeconds(0.5));

        _triggers.ShouldBe(2);
    }

    [Fact]
    public void Order_of_pressing_does_not_matter()
    {
        _gamepad.Press(_pad, GamepadButtons.Start);
        _gamepad.Press(_pad, GamepadButtons.Start | GamepadButtons.RB);
        _gamepad.Press(_pad, Chord);
        _time.Advance(TimeSpan.FromSeconds(0.5));

        _triggers.ShouldBe(1);
    }

    [Fact]
    public void Missing_button_prevents_triggering()
    {
        _gamepad.Press(_pad, GamepadButtons.LB | GamepadButtons.RB);
        _time.Advance(TimeSpan.FromSeconds(3));

        _triggers.ShouldBe(0);
    }

    [Fact]
    public void Unassigned_combo_never_triggers()
    {
        _settings.Current = _settings.Current with { Combo = default };

        _gamepad.Press(_pad, Chord);
        _time.Advance(TimeSpan.FromSeconds(3));

        _triggers.ShouldBe(0);
    }

    [Fact]
    public void Trigger_follows_the_configured_hold_time()
    {
        _settings.Current = _settings.Current with
        {
            App = _settings.Current.App with { HoldTime = TimeSpan.FromSeconds(1.5) },
        };

        _gamepad.Press(_pad, Chord);
        _time.Advance(TimeSpan.FromSeconds(1.4));
        _triggers.ShouldBe(0);
        _time.Advance(TimeSpan.FromSeconds(0.1));

        _triggers.ShouldBe(1);
    }

    [Fact]
    public void Steam_virtual_duplicate_does_not_double_the_trigger()
    {
        var virtualPad = new GamepadDevice(Guid.NewGuid(), "Steam Virtual", 0x28DE, 0x11FF);
        _gamepad.Connect(virtualPad);

        _gamepad.Press(_pad, Chord);
        _gamepad.Press(virtualPad, Chord);
        _time.Advance(TimeSpan.FromSeconds(0.5));

        _triggers.ShouldBe(1);
    }

    [Fact]
    public void Steam_virtual_device_alone_cannot_trigger_while_a_real_pad_is_connected()
    {
        var virtualPad = new GamepadDevice(Guid.NewGuid(), "Steam Virtual", 0x28DE, 0x11FF);
        _gamepad.Connect(virtualPad);

        _gamepad.Press(virtualPad, Chord);
        _time.Advance(TimeSpan.FromSeconds(3));

        _triggers.ShouldBe(0);
    }

    [Fact]
    public void Only_the_selected_gamepad_is_listened_to()
    {
        var other = new GamepadDevice(Guid.NewGuid(), "Other", 0x054C, 0x0CE6);
        _gamepad.Connect(other);
        _settings.Current = _settings.Current with
        {
            App = _settings.Current.App with { Gamepad = new GamepadSelection(_pad.Id) },
        };

        _gamepad.Press(other, Chord);
        _time.Advance(TimeSpan.FromSeconds(3));
        _triggers.ShouldBe(0);
        _gamepad.Press(_pad, Chord);
        _time.Advance(TimeSpan.FromSeconds(0.5));

        _triggers.ShouldBe(1);
    }

    [Fact]
    public void Disconnecting_the_pad_while_holding_cancels_the_trigger()
    {
        _gamepad.Press(_pad, Chord);
        _gamepad.Disconnect(_pad);
        _time.Advance(TimeSpan.FromSeconds(3));

        _triggers.ShouldBe(0);
    }

    [Fact]
    public void Suspended_detector_ignores_the_chord()
    {
        _detector.Suspend();

        _gamepad.Press(_pad, Chord);
        _time.Advance(TimeSpan.FromSeconds(3));

        _triggers.ShouldBe(0);
    }

    [Fact]
    public void Resuming_while_buttons_are_still_held_waits_for_release()
    {
        _detector.Suspend();
        _gamepad.Press(_pad, Chord);
        _detector.Resume();
        _time.Advance(TimeSpan.FromSeconds(3));
        _triggers.ShouldBe(0);

        _gamepad.Press(_pad, GamepadButtons.None);
        _gamepad.Press(_pad, Chord);
        _time.Advance(TimeSpan.FromSeconds(0.5));

        _triggers.ShouldBe(1);
    }
}
