using TvGameMode.App.Resources;
using TvGameMode.App.Tests.Support;
using TvGameMode.Core.Coordination;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Results;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Steam;

namespace TvGameMode.App.Tests.Shell;

public sealed class StatusBarViewModelTests : IDisposable
{
    private readonly ShellFixture _fixture = new();

    public void Dispose() => _fixture.Dispose();

    [Fact]
    public void Configured_application_is_ready()
    {
        _fixture.StatusBar.StatusText.ShouldBe(Strings.StatusReady);
        _fixture.StatusBar.StatusKind.ShouldBe(StatusKind.Ok);
    }

    [Fact]
    public void Unconfigured_application_asks_for_the_initial_setup()
    {
        _fixture.Coordinator.Store.Current = new AppSettings();

        _fixture.Coordinator.Coordinator.RefreshConfiguration();

        _fixture.StatusBar.StatusText.ShouldBe(Strings.StatusSetupRequired);
        _fixture.StatusBar.StatusKind.ShouldBe(StatusKind.Warning);
    }

    [Fact]
    public async Task Status_is_busy_without_the_step_text_while_switching()
    {
        var gate = new TaskCompletionSource();
        _fixture.Coordinator.Switch.Display.ApplyGate = gate;

        var switching = _fixture.Coordinator.Coordinator.SwitchAsync(Mode.Tv, CancellationToken.None);

        _fixture.StatusBar.StatusText.ShouldBe(Strings.StatusSwitching);
        _fixture.StatusBar.StatusKind.ShouldBe(StatusKind.Busy);
        gate.SetResult();
        await switching;
    }

    [Fact]
    public async Task Status_shows_warnings_after_a_switch_with_warnings()
    {
        _fixture.Coordinator.Switch.Steam.LaunchResult = StepResult.Warning(new StepFailure(FailureKind.SteamLaunchFailed));

        await _fixture.Coordinator.Coordinator.SwitchAsync(Mode.Tv, CancellationToken.None);

        _fixture.StatusBar.StatusText.ShouldBe(Strings.StatusWarnings);
        _fixture.StatusBar.StatusKind.ShouldBe(StatusKind.Warning);
    }

    [Fact]
    public async Task Status_shows_an_error_after_a_failed_switch()
    {
        _fixture.Coordinator.Switch.Display.ApplyResult = StepResult.Failed(new StepFailure(FailureKind.DisplayApplyFailed));

        await _fixture.Coordinator.Coordinator.SwitchAsync(Mode.Tv, CancellationToken.None);

        _fixture.StatusBar.StatusKind.ShouldBe(StatusKind.Error);
        _fixture.StatusBar.StatusText.ShouldStartWith("Ошибка");
    }

    [Theory]
    [InlineData(SteamState.NotRunning, "Steam: не запущен")]
    [InlineData(SteamState.Running, "Steam: запущен")]
    [InlineData(SteamState.BigPicture, "Steam: Big Picture")]
    public async Task Steam_status_follows_the_poller(SteamState state, string expected)
    {
        _fixture.Coordinator.Switch.Steam.State = state;
        var polled = new TaskCompletionSource();
        _fixture.Poller.StateChanged += (_, _) => polled.TrySetResult();

        await _fixture.Poller.StartAsync(CancellationToken.None);
        if (state != SteamState.NotRunning)
            await polled.Task.WaitAsync(TimeSpan.FromSeconds(5));

        _fixture.StatusBar.SteamText.ShouldBe(expected);
        await _fixture.Poller.StopAsync(CancellationToken.None);
    }
}
