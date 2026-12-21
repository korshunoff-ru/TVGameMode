using Microsoft.Extensions.Time.Testing;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Gamepad;
using TvGameMode.Core.Input;
using TvGameMode.Core.Tests.Support;
using TvGameMode.Core.Tests.Support.Fakes;

namespace TvGameMode.Core.Tests.Input;

public sealed class ComboRecorderTests : IDisposable
{
    private readonly FakeTimeProvider _time = new();
    private readonly FakeGamepadService _gamepad = new();
    private readonly FakeSettingsAccessor _settings = new(SettingsFactory.Configured());
    private readonly GamepadDevice _pad = new(Guid.NewGuid(), "Xbox", 0x045E, 0x0B12);
    private readonly ComboDetector _detector;
    private readonly ComboRecorder _recorder;
    private readonly List<Combo?> _finished = [];
    private int _triggers;

    public ComboRecorderTests()
    {
        _gamepad.Connect(_pad);
        _detector = new ComboDetector(_gamepad, _settings, _time);
        _detector.ComboTriggered += (_, _) => _triggers++;
        _recorder = new ComboRecorder(_gamepad, _settings, _detector, _time);
        _recorder.Finished += (_, combo) => _finished.Add(combo);
    }

    public void Dispose()
    {
        _recorder.Dispose();
        _detector.Dispose();
    }

    [Fact]
    public void Old_combo_does_not_trigger_while_recording()
    {
        _recorder.Start();

        _gamepad.Press(_pad, GamepadButtons.LB | GamepadButtons.RB | GamepadButtons.Start);
        _time.Advance(TimeSpan.FromSeconds(3));

        _triggers.ShouldBe(0);
    }

    [Fact]
    public void Pressed_buttons_are_added_and_repeats_are_ignored()
    {
        _recorder.Start();

        _gamepad.Press(_pad, GamepadButtons.A);
        _gamepad.Press(_pad, GamepadButtons.None);
        _gamepad.Press(_pad, GamepadButtons.A);
        _gamepad.Press(_pad, GamepadButtons.A | GamepadButtons.B);

        _recorder.Current.Buttons.ShouldBe(GamepadButtons.A | GamepadButtons.B);
    }

    [Fact]
    public void Recording_stops_growing_at_four_buttons()
    {
        _recorder.Start();

        _gamepad.Press(_pad, GamepadButtons.A | GamepadButtons.B | GamepadButtons.X | GamepadButtons.Y);
        _gamepad.Press(_pad, GamepadButtons.A | GamepadButtons.B | GamepadButtons.X | GamepadButtons.Y | GamepadButtons.LB);

        _recorder.Current.ButtonCount.ShouldBe(4);
        _recorder.Current.Buttons.HasFlag(GamepadButtons.LB).ShouldBeFalse();
    }

    [Fact]
    public void Commit_is_refused_with_fewer_than_two_buttons()
    {
        _recorder.Start();
        _gamepad.Press(_pad, GamepadButtons.A);

        _recorder.TryCommit().ShouldBeFalse();

        _recorder.IsRecording.ShouldBeTrue();
        _finished.ShouldBeEmpty();
    }

    [Fact]
    public void Commit_returns_the_recorded_combo_and_resumes_the_detector()
    {
        _recorder.Start();
        _gamepad.Press(_pad, GamepadButtons.X | GamepadButtons.Y);
        _gamepad.Press(_pad, GamepadButtons.None);

        _recorder.TryCommit().ShouldBeTrue();

        _recorder.IsRecording.ShouldBeFalse();
        _finished.ShouldBe([new Combo(GamepadButtons.X | GamepadButtons.Y)]);
        _settings.Current = _settings.Current with { Combo = _finished[0]!.Value };
        _gamepad.Press(_pad, GamepadButtons.X | GamepadButtons.Y);
        _time.Advance(TimeSpan.FromSeconds(0.5));
        _triggers.ShouldBe(1);
    }

    [Fact]
    public void Cancel_discards_the_recording_and_resumes_the_detector()
    {
        _recorder.Start();
        _gamepad.Press(_pad, GamepadButtons.X | GamepadButtons.Y);

        _recorder.Cancel();

        _finished.ShouldBe([null]);
        _gamepad.Press(_pad, GamepadButtons.None);
        _gamepad.Press(_pad, GamepadButtons.LB | GamepadButtons.RB | GamepadButtons.Start);
        _time.Advance(TimeSpan.FromSeconds(0.5));
        _triggers.ShouldBe(1);
    }

    [Fact]
    public void Clear_removes_recorded_buttons_but_keeps_recording()
    {
        _recorder.Start();
        _gamepad.Press(_pad, GamepadButtons.A | GamepadButtons.B);

        _recorder.Clear();

        _recorder.Current.ButtonCount.ShouldBe(0);
        _recorder.IsRecording.ShouldBeTrue();
    }

    [Fact]
    public void Recording_is_cancelled_after_fifteen_idle_seconds()
    {
        _recorder.Start();

        _time.Advance(TimeSpan.FromSeconds(14.9));
        _recorder.IsRecording.ShouldBeTrue();
        _time.Advance(TimeSpan.FromSeconds(0.1));

        _recorder.IsRecording.ShouldBeFalse();
        _finished.ShouldBe([null]);
    }

    [Fact]
    public void A_button_press_restarts_the_idle_timeout()
    {
        _recorder.Start();
        _time.Advance(TimeSpan.FromSeconds(10));

        _gamepad.Press(_pad, GamepadButtons.A);
        _time.Advance(TimeSpan.FromSeconds(14));

        _recorder.IsRecording.ShouldBeTrue();
    }

    [Fact]
    public void Buttons_pressed_while_not_recording_are_ignored()
    {
        _gamepad.Press(_pad, GamepadButtons.A | GamepadButtons.B);

        _recorder.Current.ButtonCount.ShouldBe(0);
    }
}
