using TvGameMode.Core.Input;

namespace TvGameMode.Core.Coordination;

public sealed class ComboSwitchTrigger : IDisposable
{
    private readonly ComboDetector _detector;
    private readonly ModeCoordinator _coordinator;
    private readonly SetupWarningThrottle _throttle;

    public ComboSwitchTrigger(ComboDetector detector, ModeCoordinator coordinator, SetupWarningThrottle throttle)
    {
        _detector = detector;
        _coordinator = coordinator;
        _throttle = throttle;
        _detector.ComboTriggered += OnComboTriggered;
    }

    public Task? LastHandling { get; private set; }

    public void Dispose() => _detector.ComboTriggered -= OnComboTriggered;

    private void OnComboTriggered(object? sender, EventArgs e) => LastHandling = HandleAsync();

    private async Task HandleAsync()
    {
        if (_coordinator.State.IsConfigured)
            await _coordinator.ToggleAsync(CancellationToken.None).ConfigureAwait(false);
        else if (_throttle.TryAcquire())
            await _coordinator.WarnSetupRequiredAsync(CancellationToken.None).ConfigureAwait(false);
    }
}
