using TvGameMode.App.Services;
using TvGameMode.Core.Steam;
using TvGameMode.Core.Tests.Support;
using TvGameMode.Core.Tests.Support.Fakes;

namespace TvGameMode.App.Tests.Shell;

public sealed class SteamStatusPollerTests
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(3);
    private static readonly TimeSpan WaitLimit = TimeSpan.FromSeconds(5);

    private readonly ObservableTimeProvider _time = new();
    private readonly FakeSteamService _steam = new();

    [Fact]
    public async Task Poller_reads_the_state_immediately_and_again_every_three_seconds()
    {
        _steam.State = SteamState.Running;
        var poller = new SteamStatusPoller(_steam, _time);
        var first = new TaskCompletionSource<SteamState>();
        poller.StateChanged += (_, state) => first.TrySetResult(state);

        await poller.StartAsync(CancellationToken.None);
        (await first.Task.WaitAsync(WaitLimit)).ShouldBe(SteamState.Running);

        var second = new TaskCompletionSource<SteamState>();
        poller.StateChanged += (_, state) => second.TrySetResult(state);
        _steam.State = SteamState.BigPicture;
        await _time.AdvanceWhenTimerCreatedAsync(1, PollInterval);

        (await second.Task.WaitAsync(WaitLimit)).ShouldBe(SteamState.BigPicture);
        await poller.StopAsync(CancellationToken.None);
    }
}
