using TvGameMode.Core.Coordination;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Gamepad;
using TvGameMode.Core.Ports;

namespace TvGameMode.Core.Input;

public sealed class ComboRecordingController : IDisposable
{
    private readonly ComboRecorder _recorder;
    private readonly ISettingsStore _settings;
    private readonly IGamepadService _gamepad;
    private readonly ModeCoordinator _coordinator;
    private ComboRecordingOutcome? _pendingOutcome;

    public ComboRecordingController(ComboRecorder recorder, ISettingsStore settings, IGamepadService gamepad, ModeCoordinator coordinator)
    {
        _recorder = recorder;
        _settings = settings;
        _gamepad = gamepad;
        _coordinator = coordinator;
        _recorder.Changed += OnRecorderChanged;
        _recorder.Finished += OnRecorderFinished;
        _gamepad.DeviceDisconnected += OnDeviceDisconnected;
    }

    public event EventHandler<Combo>? Changed;

    public event EventHandler<ComboRecordingOutcome>? Finished;

    public Task? LastSaving { get; private set; }

    public ComboRecordingMode Mode { get; private set; }

    public bool IsRecording => _recorder.IsRecording;

    public Combo Recorded => _recorder.Current;

    public Combo Saved => _settings.Current.Combo;

    public TimeSpan HoldTime => _settings.Current.App.HoldTime;

    public bool HasGamepad => _gamepad.ListDevices().Count > 0;

    public void Start(ComboRecordingMode mode = ComboRecordingMode.Limited)
    {
        Mode = mode;
        _recorder.Start(mode);
    }

    public void Clear() => _recorder.Clear();

    public void Commit() => _recorder.TryCommit();

    public void Cancel() => CancelWith(ComboRecordingOutcome.Cancelled);

    public void Dispose()
    {
        _recorder.Changed -= OnRecorderChanged;
        _recorder.Finished -= OnRecorderFinished;
        _gamepad.DeviceDisconnected -= OnDeviceDisconnected;
    }

    private void CancelWith(ComboRecordingOutcome outcome)
    {
        if (!IsRecording)
            return;

        _pendingOutcome = outcome;
        _recorder.Cancel();
    }

    private void OnRecorderChanged(object? sender, Combo combo) => Changed?.Invoke(this, combo);

    private void OnDeviceDisconnected(object? sender, GamepadDevice device)
    {
        if (IsRecording && !HasGamepad)
            CancelWith(ComboRecordingOutcome.GamepadLost);
    }

    private void OnRecorderFinished(object? sender, Combo? combo)
    {
        var outcome = _pendingOutcome ?? ComboRecordingOutcome.TimedOut;
        _pendingOutcome = null;
        if (combo is { } recorded)
            LastSaving = SaveAsync(recorded);
        else
            Finished?.Invoke(this, outcome);
    }

    private async Task SaveAsync(Combo combo)
    {
        await _settings.UpdateAsync(current => current with { Combo = combo }, CancellationToken.None).ConfigureAwait(false);
        _coordinator.RefreshConfiguration();
        Finished?.Invoke(this, ComboRecordingOutcome.Saved);
    }
}
