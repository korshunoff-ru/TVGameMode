using Shouldly;
using TvGameMode.Core.Coordination;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Tests.Support;

namespace TvGameMode.Core.Tests.Coordination;

public sealed class StreamEndWatcherTests
{
    private readonly CoordinatorFixture _fixture = new();
    private readonly StreamEndWatcher _watcher;

    public StreamEndWatcherTests()
    {
        var settings = _fixture.Store.Current;
        _fixture.Store.UpdateAsync(current => current with { SmartTv = settings.SmartTv with { UseSteamLink = true } }, CancellationToken.None);
        _fixture.Coordinator.RefreshConfiguration();
        _fixture.Coordinator.ApplyDetectedMode(Mode.Tv);
        _watcher = new StreamEndWatcher(_fixture.Coordinator, _fixture.Store, _fixture.Switch.Stream, _fixture.Switch.Time);
    }

    [Fact]
    public async Task Returns_to_pc_when_the_stream_stays_ended()
    {
        await SeeStreamAndEndIt();

        await CheckAfter(TimeSpan.FromSeconds(10));

        _fixture.Coordinator.State.ActiveMode.ShouldBe(Mode.Pc);
    }

    [Fact]
    public async Task Keeps_tv_mode_when_the_stream_comes_back_quickly()
    {
        await SeeStreamAndEndIt();
        _fixture.Switch.Stream.Start();

        await CheckAfter(TimeSpan.FromSeconds(10));

        _fixture.Coordinator.State.ActiveMode.ShouldBe(Mode.Tv);
    }

    [Fact]
    public async Task Keeps_tv_mode_when_no_stream_was_seen()
    {
        await _watcher.CheckAsync(CancellationToken.None);

        await CheckAfter(TimeSpan.FromSeconds(10));

        _fixture.Coordinator.State.ActiveMode.ShouldBe(Mode.Tv);
    }

    private async Task SeeStreamAndEndIt()
    {
        _fixture.Switch.Stream.Start();
        await _watcher.CheckAsync(CancellationToken.None);
        _fixture.Switch.Stream.End();
        await _watcher.CheckAsync(CancellationToken.None);
    }

    private async Task CheckAfter(TimeSpan elapsed)
    {
        _fixture.Switch.Time.Advance(elapsed);
        await _watcher.CheckAsync(CancellationToken.None);
    }
}
