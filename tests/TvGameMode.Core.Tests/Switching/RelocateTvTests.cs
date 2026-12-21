using TvGameMode.Core.Domain;
using TvGameMode.Core.Results;
using TvGameMode.Core.Switching;
using TvGameMode.Core.Tests.Support;

namespace TvGameMode.Core.Tests.Switching;

public sealed class RelocateTvTests
{
    private static readonly IpAddressV4 MovedAddress = SettingsFactory.Ip("192.168.1.99");

    private readonly SwitchFixture _fixture = new();

    [Fact]
    public async Task Reachable_tv_is_not_searched_for()
    {
        await _fixture.RunAsync(Mode.Tv);

        _fixture.Relocator.RelocationCount.ShouldBe(0);
    }

    [Fact]
    public async Task Tv_that_stays_silent_after_wake_on_lan_is_searched_for_by_identity()
    {
        _fixture.Reachability.IsReachable = false;
        _fixture.Reachability.BecomesReachableWhileWaiting = false;

        await _fixture.RunAsync(Mode.Tv);

        _fixture.Relocator.RelocationCount.ShouldBe(1);
    }

    [Fact]
    public async Task Moved_tv_is_used_at_its_new_address_for_the_rest_of_the_switch()
    {
        _fixture.Reachability.IsReachable = false;
        _fixture.Reachability.BecomesReachableWhileWaiting = false;
        _fixture.Relocator.NewAddress = MovedAddress;
        _fixture.Reachability.ReachableAddresses = [MovedAddress];

        var result = await _fixture.RunAsync(Mode.Tv);

        result.Outcome.ShouldBe(SwitchOutcome.CompletedWithWarnings);
        _fixture.Reachability.Probed.Last().Ip.ShouldBe(MovedAddress);
        _fixture.Tv.InputSwitcher.Switched.ShouldBe([2]);
        _fixture.Tv.WakeUpControl.WakeUpCount.ShouldBe(1);
    }

    [Fact]
    public async Task Tv_that_cannot_be_found_keeps_the_unreachable_warning_and_skips_the_input_change()
    {
        _fixture.Reachability.IsReachable = false;
        _fixture.Reachability.BecomesReachableWhileWaiting = false;
        _fixture.Relocator.NewAddress = null;

        var result = await _fixture.RunAsync(Mode.Tv);

        result.Outcome.ShouldBe(SwitchOutcome.CompletedWithWarnings);
        result.Failures.ShouldContain(failure => failure.Kind == FailureKind.TvUnreachable);
        _fixture.Tv.InputSwitcher.Switched.ShouldBeEmpty();
    }

    [Fact]
    public async Task Relocation_is_skipped_when_network_control_is_off()
    {
        _fixture.Settings = _fixture.Settings with { SmartTv = _fixture.Settings.SmartTv with { IsEnabled = false } };

        await _fixture.RunAsync(Mode.Tv);

        _fixture.Relocator.RelocationCount.ShouldBe(0);
    }

    [Fact]
    public async Task Switching_to_pc_never_searches_for_the_tv()
    {
        _fixture.Reachability.IsReachable = false;

        await _fixture.RunAsync(Mode.Pc);

        _fixture.Relocator.RelocationCount.ShouldBe(0);
    }
}
