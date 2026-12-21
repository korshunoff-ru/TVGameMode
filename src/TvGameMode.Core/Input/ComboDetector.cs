using TvGameMode.Core.Domain;
using TvGameMode.Core.Gamepad;
using TvGameMode.Core.Ports;

namespace TvGameMode.Core.Input;

public sealed class ComboDetector : IDisposable
{
    private readonly object _gate = new();
    private readonly IGamepadService _gamepad;
    private readonly ISettingsAccessor _settings;
    private readonly GamepadSourceFilter _filter;
    private readonly PressedButtons _pressed = new();
    private readonly ITimer _holdTimer;
    private bool _isHoldRunning;
    private bool _isLatched;
    private bool _isSuspended;

    public ComboDetector(IGamepadService gamepad, ISettingsAccessor settings, TimeProvider time)
    {
        _gamepad = gamepad;
        _settings = settings;
        _filter = new GamepadSourceFilter(gamepad, settings);
        _holdTimer = time.CreateTimer(_ => OnHoldElapsed(), null, Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
        _gamepad.StateChanged += OnStateChanged;
        _gamepad.DeviceDisconnected += OnDeviceDisconnected;
    }

    public event EventHandler? ComboTriggered;

    public void Suspend()
    {
        lock (_gate)
        {
            _isSuspended = true;
            CancelHold();
        }
    }

    public void Resume()
    {
        lock (_gate)
        {
            _isSuspended = false;
            _isLatched = _pressed.Merged != GamepadButtons.None;
        }
    }

    public void Dispose()
    {
        _gamepad.StateChanged -= OnStateChanged;
        _gamepad.DeviceDisconnected -= OnDeviceDisconnected;
        _holdTimer.Dispose();
    }

    private void OnStateChanged(object? sender, GamepadStateChange change)
    {
        if (!_filter.Accepts(change.Device))
            return;

        lock (_gate)
        {
            _pressed.Update(change.Device, change.Pressed);
            Evaluate();
        }
    }

    private void OnDeviceDisconnected(object? sender, GamepadDevice device)
    {
        lock (_gate)
        {
            _pressed.Remove(device);
            Evaluate();
        }
    }

    private void Evaluate()
    {
        if (_pressed.Merged == GamepadButtons.None)
            _isLatched = false;

        if (IsComboHeld() && !_isHoldRunning)
            StartHold();
        else if (!IsComboHeld())
            CancelHold();
    }

    private bool IsComboHeld()
    {
        var combo = _settings.Current.Combo;
        return !_isSuspended && !_isLatched && combo.IsAssigned && _pressed.Merged.HasFlag(combo.Buttons);
    }

    private void StartHold()
    {
        _isHoldRunning = true;
        _holdTimer.Change(_settings.Current.App.HoldTime, Timeout.InfiniteTimeSpan);
    }

    private void CancelHold()
    {
        _isHoldRunning = false;
        _holdTimer.Change(Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
    }

    private void OnHoldElapsed()
    {
        lock (_gate)
        {
            if (!_isHoldRunning || !IsComboHeld())
                return;

            _isLatched = true;
            CancelHold();
        }

        ComboTriggered?.Invoke(this, EventArgs.Empty);
    }
}
