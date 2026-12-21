using Microsoft.Extensions.Time.Testing;
using TvGameMode.Core.Coordination;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Gamepad;
using TvGameMode.Core.Input;
using TvGameMode.Core.Notifications;
using TvGameMode.Core.Results;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Tests.Support;
using TvGameMode.Core.Tests.Support.Fakes;

namespace TvGameMode.Core.Tests.Coordination;

public sealed class NotificationRulesTests
{
    private readonly CoordinatorFixture _fixture = new();

    [Fact]
    public async Task Success_shows_an_in_window_toast_but_no_system_notification_while_the_window_is_visible()
    {
        await _fixture.Coordinator.SwitchAsync(Mode.Tv, CancellationToken.None);

        _fixture.Toasts.ShouldHaveSingleItem().Topic.ShouldBe(NotificationTopic.SwitchedToTv);
        _fixture.SystemNotifications.Sent.ShouldBeEmpty();
    }

    [Fact]
    public async Task Hidden_window_with_notifications_on_gets_a_system_notification()
    {
        _fixture.Window.IsHidden = true;

        await _fixture.Coordinator.SwitchAsync(Mode.Tv, CancellationToken.None);

        _fixture.SystemNotifications.Sent.ShouldHaveSingleItem().Topic.ShouldBe(NotificationTopic.SwitchedToTv);
    }

    [Fact]
    public async Task Hidden_window_with_notifications_off_gets_no_system_notification_for_success()
    {
        _fixture.Window.IsHidden = true;
        _fixture.Store.Current = _fixture.Store.Current with { App = new ShellSettings { Notifications = false } };

        await _fixture.Coordinator.SwitchAsync(Mode.Tv, CancellationToken.None);

        _fixture.SystemNotifications.Sent.ShouldBeEmpty();
        _fixture.Toasts.ShouldHaveSingleItem();
    }

    [Fact]
    public async Task Errors_are_shown_as_system_notifications_even_when_notifications_are_off()
    {
        _fixture.Window.IsHidden = true;
        _fixture.Store.Current = _fixture.Store.Current with { App = new ShellSettings { Notifications = false } };
        _fixture.Switch.Display.ApplyResult = StepResult.Failed(new StepFailure(FailureKind.DisplayApplyFailed));

        await _fixture.Coordinator.SwitchAsync(Mode.Tv, CancellationToken.None);

        var sent = _fixture.SystemNotifications.Sent.ShouldHaveSingleItem();
        sent.Kind.ShouldBe(NotificationKind.Error);
        sent.Topic.ShouldBe(NotificationTopic.SwitchFailed);
    }

    [Fact]
    public async Task Unreachable_tv_raises_a_warning_toast_before_the_summary()
    {
        _fixture.Switch.Reachability.IsReachable = false;

        await _fixture.Coordinator.SwitchAsync(Mode.Tv, CancellationToken.None);

        _fixture.Toasts.Select(toast => toast.Topic).ShouldBe(
            [NotificationTopic.TvDidNotRespond, NotificationTopic.SwitchedWithWarnings]);
        _fixture.Toasts[0].Kind.ShouldBe(NotificationKind.Warning);
    }

    [Fact]
    public async Task Rejected_tv_key_raises_a_warning_asking_to_pair_again()
    {
        _fixture.Switch.Tv.InputSwitcher.Result = StepResult.Failed(new StepFailure(FailureKind.PairingKeyInvalid));

        await _fixture.Coordinator.SwitchAsync(Mode.Tv, CancellationToken.None);

        _fixture.Toasts.ShouldContain(toast => toast.Topic == NotificationTopic.TvPairingLost && toast.Kind == NotificationKind.Warning);
    }

    [Fact]
    public async Task Missing_steam_raises_an_error_toast()
    {
        _fixture.Switch.Steam.LaunchResult = StepResult.Failed(new StepFailure(FailureKind.SteamNotFound));

        await _fixture.Coordinator.SwitchAsync(Mode.Tv, CancellationToken.None);

        _fixture.Toasts.ShouldContain(toast => toast.Topic == NotificationTopic.SteamNotFound && toast.Kind == NotificationKind.Error);
    }

    [Fact]
    public async Task Combo_toggles_the_mode_when_configured()
    {
        using var rig = new ComboRig(_fixture);

        await rig.HoldComboAsync();

        _fixture.Coordinator.State.ActiveMode.ShouldBe(Mode.Tv);
    }

    [Fact]
    public async Task Combo_on_unconfigured_app_only_warns_and_throttles_to_once_per_five_seconds()
    {
        _fixture.Store.Current = _fixture.Store.Current with { SmartTv = new SmartTvSettings(), Displays = new DisplayAssignment() };
        _fixture.Coordinator.RefreshConfiguration();
        using var rig = new ComboRig(_fixture);

        await rig.HoldComboAsync();
        await rig.HoldComboAsync();
        rig.Time.Advance(TimeSpan.FromSeconds(5));
        await rig.HoldComboAsync();

        _fixture.Switch.Display.Applied.ShouldBeEmpty();
        _fixture.Toasts.Count(toast => toast.Topic == NotificationTopic.SetupRequired).ShouldBe(2);
    }

    private sealed class ComboRig : IDisposable
    {
        private readonly GamepadDevice _pad = new(Guid.NewGuid(), "Xbox", 0x045E, 0x0B12);
        private readonly FakeGamepadService _gamepad = new();
        private readonly ComboDetector _detector;
        private readonly ComboSwitchTrigger _trigger;

        public ComboRig(CoordinatorFixture fixture)
        {
            _gamepad.Connect(_pad);
            _detector = new ComboDetector(_gamepad, fixture.Store, Time);
            _trigger = new ComboSwitchTrigger(_detector, fixture.Coordinator, new SetupWarningThrottle(Time));
        }

        public FakeTimeProvider Time { get; } = new();

        public async Task HoldComboAsync()
        {
            _gamepad.Press(_pad, GamepadButtons.LB | GamepadButtons.RB | GamepadButtons.Start);
            Time.Advance(TimeSpan.FromSeconds(0.5));
            _gamepad.Press(_pad, GamepadButtons.None);
            if (_trigger.LastHandling is { } handling)
                await handling;
        }

        public void Dispose()
        {
            _trigger.Dispose();
            _detector.Dispose();
        }
    }
}
