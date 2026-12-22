using TvGameMode.Core.Domain;
using TvGameMode.Core.Notifications;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Switching;
using TvGameMode.Core.Validation;

namespace TvGameMode.Core.Coordination;

public sealed class ModeCoordinator(SwitchPipeline pipeline, ISettingsStore settings, NotificationPublisher publisher)
{
    private CoordinatorState _state = new(null, false, false, StatusKind.Ok, null);

    public event EventHandler<CoordinatorState>? StateChanged;

    public CoordinatorState State => _state;

    public void RefreshConfiguration() =>
        Update(_state with { IsConfigured = SettingsCompleteness.IsComplete(settings.Current) });

    public void ApplyDetectedMode(Mode? mode)
    {
        if (!_state.IsSwitching)
            Update(_state with { ActiveMode = mode });
    }

    public Task ToggleAsync(CancellationToken cancellationToken) =>
        SwitchAsync(_state.ActiveMode == Mode.Tv ? Mode.Pc : Mode.Tv, cancellationToken);

    public Task WarnSetupRequiredAsync(CancellationToken cancellationToken) =>
        publisher.PublishAsync(new Notification(NotificationKind.Warning, NotificationTopic.SetupRequired), cancellationToken);

    public async Task SwitchAsync(Mode target, CancellationToken cancellationToken)
    {
        if (!_state.IsConfigured || _state.IsSwitching)
            return;

        Update(_state with { IsSwitching = true, Status = StatusKind.Busy, Progress = null, TargetMode = target });
        var progress = new DelegateProgress<SwitchProgress>(report => Update(_state with { Progress = report }));
        var request = new SwitchRequest(settings.Current, target);
        var result = await Task.Run(() => pipeline.RunAsync(request, progress, cancellationToken), CancellationToken.None).ConfigureAwait(false);
        await CompleteAsync(target, result, cancellationToken).ConfigureAwait(false);
    }

    private async Task CompleteAsync(Mode target, SwitchResult result, CancellationToken cancellationToken)
    {
        var isApplied = result.Outcome is SwitchOutcome.Success or SwitchOutcome.CompletedWithWarnings;
        if (isApplied)
            await settings.UpdateAsync(current => current with { LastMode = target }, cancellationToken).ConfigureAwait(false);

        Update(_state with
        {
            IsSwitching = false,
            Progress = null,
            TargetMode = null,
            ActiveMode = isApplied ? target : _state.ActiveMode,
            Status = StatusFor(result.Outcome),
        });

        foreach (var notification in SwitchNotifications.For(target, result))
            await publisher.PublishAsync(notification, cancellationToken).ConfigureAwait(false);
    }

    private static StatusKind StatusFor(SwitchOutcome outcome) =>
        outcome switch
        {
            SwitchOutcome.Success => StatusKind.Ok,
            SwitchOutcome.CompletedWithWarnings => StatusKind.Warning,
            _ => StatusKind.Error,
        };

    private void Update(CoordinatorState next)
    {
        _state = next;
        StateChanged?.Invoke(this, next);
    }
}
