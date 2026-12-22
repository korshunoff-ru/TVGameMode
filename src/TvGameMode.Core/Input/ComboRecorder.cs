using TvGameMode.Core.Domain;
using TvGameMode.Core.Gamepad;
using TvGameMode.Core.Ports;

namespace TvGameMode.Core.Input;

public sealed class ComboRecorder : IDisposable
{
    private static readonly TimeSpan IdleTimeout = TimeSpan.FromSeconds(15);

    private readonly object _gate = new();
    private readonly IGamepadService _gamepad;
    private readonly ComboDetector _detector;
    private readonly GamepadSourceFilter _filter;
    private readonly PressedButtons _pressed = new();
    private readonly ITimer _idleTimer;
    private GamepadButtons _recorded;
    private TimeSpan _timeout = IdleTimeout;

    public ComboRecorder(IGamepadService gamepad, ISettingsAccessor settings, ComboDetector detector, TimeProvider time)
    {
        _gamepad = gamepad;
        _detector = detector;
        _filter = new GamepadSourceFilter(gamepad, settings);
        _idleTimer = time.CreateTimer(_ => Cancel(), null, Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
        _gamepad.StateChanged += OnStateChanged;
    }

    public event EventHandler<Combo>? Changed;

    public event EventHandler<Combo?>? Finished;

    public bool IsRecording { get; private set; }

    public Combo Current => new(_recorded);

    public void Start(ComboRecordingMode mode = ComboRecordingMode.Limited)
    {
        lock (_gate)
        {
            _timeout = mode == ComboRecordingMode.Limited ? IdleTimeout : Timeout.InfiniteTimeSpan;
            _recorded = GamepadButtons.None;
            IsRecording = true;
            _detector.Suspend();
            _idleTimer.Change(_timeout, Timeout.InfiniteTimeSpan);
        }

        Changed?.Invoke(this, Current);
    }

    public void Clear()
    {
        lock (_gate)
        {
            if (!IsRecording)
                return;

            _recorded = GamepadButtons.None;
            _idleTimer.Change(_timeout, Timeout.InfiniteTimeSpan);
        }

        Changed?.Invoke(this, Current);
    }

    public void Cancel() => Finish(committed: false);

    public bool TryCommit()
    {
        if (!IsRecording || !Current.IsAssigned)
            return false;

        Finish(committed: true);
        return true;
    }

    public void Dispose()
    {
        _gamepad.StateChanged -= OnStateChanged;
        _idleTimer.Dispose();
    }

    private void OnStateChanged(object? sender, GamepadStateChange change)
    {
        if (!_filter.Accepts(change.Device))
            return;

        var isChanged = false;
        lock (_gate)
        {
            var newlyPressed = _pressed.Update(change.Device, change.Pressed);
            isChanged = IsRecording && Add(newlyPressed);
        }

        if (isChanged)
            Changed?.Invoke(this, Current);
    }

    private bool Add(GamepadButtons newlyPressed)
    {
        var before = _recorded;
        foreach (var button in Enum.GetValues<GamepadButtons>().Where(button => button != GamepadButtons.None && newlyPressed.HasFlag(button)))
        {
            if (Current.ButtonCount < Combo.MaxButtons)
                _recorded |= button;
        }

        if (before != _recorded)
            _idleTimer.Change(_timeout, Timeout.InfiniteTimeSpan);

        return before != _recorded;
    }

    private void Finish(bool committed)
    {
        Combo? result;
        lock (_gate)
        {
            if (!IsRecording)
                return;

            IsRecording = false;
            _idleTimer.Change(Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
            result = committed ? Current : null;
            _detector.Resume();
        }

        Finished?.Invoke(this, result);
    }
}
