using TvGameMode.Core.Tv;
using TvGameMode.Tv.Network.Reachability;
using TvGameMode.Tv.Tests.Support;

namespace TvGameMode.Tv.Tests.Network;

public sealed class TvReachabilityTests
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromMilliseconds(500);
    private static readonly TimeSpan ProbeTimeout = TimeSpan.FromSeconds(1);

    private readonly DrivenTimeProvider _time = new();
    private readonly TvEndpoint _endpoint = new(Ips.Tv, Ips.ParsePort(3001));

    [Fact]
    public async Task Waiting_stops_as_soon_as_the_tv_answers()
    {
        var connector = new FakeTcpConnector(attempt => attempt == 3);
        var reachability = new TvReachability(connector, _time);

        var reachable = await _time.DriveAsync(
            reachability.WaitUntilReachableAsync(_endpoint, TimeSpan.FromSeconds(5), CancellationToken.None),
            PollInterval);

        reachable.ShouldBeTrue();
        connector.Attempts.ShouldBe(3);
    }

    [Fact]
    public async Task Waiting_gives_up_after_the_boot_wait_with_polls_every_half_second()
    {
        var connector = new FakeTcpConnector(_ => false);
        var reachability = new TvReachability(connector, _time);

        var reachable = await _time.DriveAsync(
            reachability.WaitUntilReachableAsync(_endpoint, TimeSpan.FromSeconds(2), CancellationToken.None),
            PollInterval);

        reachable.ShouldBeFalse();
        connector.Attempts.ShouldBe(5);
    }

    [Fact]
    public async Task Tv_is_reachable_when_connection_succeeds()
    {
        var reachability = new TvReachability(new FakeTcpConnector(_ => true), _time);

        var reachable = await reachability.IsReachableAsync(_endpoint, CancellationToken.None);

        reachable.ShouldBeTrue();
    }

    [Fact]
    public async Task Tv_is_unreachable_when_connection_hangs_longer_than_one_second()
    {
        var reachability = new TvReachability(new FakeTcpConnector(_ => true) { NeverAnswers = true }, _time);

        var reachable = await _time.DriveAsync(reachability.IsReachableAsync(_endpoint, CancellationToken.None), ProbeTimeout);

        reachable.ShouldBeFalse();
    }

    [Fact]
    public async Task Caller_cancellation_is_not_reported_as_unreachable()
    {
        var reachability = new TvReachability(new FakeTcpConnector(_ => true) { NeverAnswers = true }, _time);
        using var cancellation = new CancellationTokenSource();

        var pending = reachability.IsReachableAsync(_endpoint, cancellation.Token);
        await cancellation.CancelAsync();

        await Should.ThrowAsync<OperationCanceledException>(() => pending);
    }
}
