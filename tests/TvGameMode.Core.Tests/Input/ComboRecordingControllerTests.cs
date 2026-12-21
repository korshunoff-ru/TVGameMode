using Microsoft.Extensions.Time.Testing;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Gamepad;
using TvGameMode.Core.Input;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Tests.Support;
using TvGameMode.Core.Tests.Support.Fakes;

namespace TvGameMode.Core.Tests.Input;

public sealed class ComboRecordingControllerTests : IDisposable
{
    private readonly CoordinatorFixture _coordinator = new();
    private readonly FakeGamepadService _gamepad = new();
    private readonly FakeTimeProvider _time = new();
    private readonly GamepadDevice _pad = new(Guid.NewGuid(), "Xbox", 0x045E, 0x0B12);
    private readonly ComboDetector _detector;
    private readonly ComboRecorder _recorder;
    private readonly ComboRecordingController _controller;
    private readonly List<ComboRecordingOutcome> _outcomes = [];

    public ComboRecordingControllerTests()
    {
        _gamepad.Connect(_pad);
        _detector = new ComboDetector(_gamepad, _coordinator.Store, _time);
        _recorder = new ComboRecorder(_gamepad, _coordinator.Store, _detector, _time);
        _controller = new ComboRecordingController(_recorder, _coordinator.Store, _gamepad, _coordinator.Coordinator);
        _controller.Finished += (_, outcome) => _outcomes.Add(outcome);
    }

    public void Dispose()
    {
        _controller.Dispose();
        _recorder.Dispose();
        _detector.Dispose();
    }

    [Fact]
    public async Task Committed_combo_is_saved_immediately_and_reported()
    {
        _controller.Start();
        _gamepad.Press(_pad, GamepadButtons.X | GamepadButtons.Y);

        _controller.Commit();
        await _controller.LastSaving!;

        _coordinator.Store.Current.Combo.Buttons.ShouldBe(GamepadButtons.X | GamepadButtons.Y);
        _outcomes.ShouldBe([ComboRecordingOutcome.Saved]);
    }

    [Fact]
    public void Saving_a_combo_completes_the_setup_when_only_the_combo_was_missing()
    {
        _coordinator.Store.Current = _coordinator.Store.Current with { Combo = default };
        _coordinator.Coordinator.RefreshConfiguration();
        _coordinator.Coordinator.State.IsConfigured.ShouldBeFalse();
        _controller.Start();
        _gamepad.Press(_pad, GamepadButtons.X | GamepadButtons.Y);

        _controller.Commit();

        _coordinator.Coordinator.State.IsConfigured.ShouldBeTrue();
    }

    [Fact]
    public void User_cancel_keeps_the_previous_combo_and_reports_cancellation()
    {
        var previous = _coordinator.Store.Current.Combo;
        _controller.Start();
        _gamepad.Press(_pad, GamepadButtons.X | GamepadButtons.Y);

        _controller.Cancel();

        _coordinator.Store.Current.Combo.ShouldBe(previous);
        _outcomes.ShouldBe([ComboRecordingOutcome.Cancelled]);
    }

    [Fact]
    public void Fifteen_seconds_without_presses_cancel_the_recording_as_a_timeout()
    {
        _controller.Start();

        _time.Advance(TimeSpan.FromSeconds(16));

        _outcomes.ShouldBe([ComboRecordingOutcome.TimedOut]);
        _controller.IsRecording.ShouldBeFalse();
    }

    [Fact]
    public void Losing_the_last_gamepad_cancels_the_recording()
    {
        _controller.Start();

        _gamepad.Disconnect(_pad);

        _outcomes.ShouldBe([ComboRecordingOutcome.GamepadLost]);
    }

    [Fact]
    public void Controller_reports_whether_a_gamepad_is_available()
    {
        _controller.HasGamepad.ShouldBeTrue();

        _gamepad.Disconnect(_pad);

        _controller.HasGamepad.ShouldBeFalse();
    }
}
