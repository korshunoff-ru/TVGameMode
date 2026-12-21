using TvGameMode.Core.Domain;
using TvGameMode.Core.Results;
using TvGameMode.Core.Security;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Switching;
using TvGameMode.Core.Tests.Support;

namespace TvGameMode.Core.Tests.Switching;

public sealed class PairingRevocationTests
{
    private static readonly PairingKey Key = new(TvPlatform.Webos, SettingsFactory.Ip("192.168.1.42"));

    private readonly SwitchFixture _fixture = new();

    public PairingRevocationTests() =>
        _fixture.Settings = _fixture.Settings with { Pairings = _fixture.Settings.Pairings.Add(Key, new Secret("client-key")) };

    [Fact]
    public async Task Rejected_key_during_the_input_change_removes_the_saved_pairing()
    {
        _fixture.Tv.InputSwitcher.Result = StepResult.Failed(new StepFailure(FailureKind.PairingKeyInvalid));

        var result = await _fixture.RunAsync(Mode.Tv);

        result.Outcome.ShouldBe(SwitchOutcome.CompletedWithWarnings);
        _fixture.Store.Current.Pairings.ContainsKey(Key).ShouldBeFalse();
    }

    [Fact]
    public async Task Rejected_key_while_turning_the_tv_off_removes_the_saved_pairing()
    {
        _fixture.Settings = _fixture.Settings with { SmartTv = _fixture.Settings.SmartTv with { TurnOffOnPc = true } };
        _fixture.Tv.PowerControl.Result = StepResult.Failed(new StepFailure(FailureKind.PairingKeyInvalid));

        await _fixture.RunAsync(Mode.Pc);

        _fixture.Store.Current.Pairings.ContainsKey(Key).ShouldBeFalse();
    }

    [Fact]
    public async Task Other_tv_failures_keep_the_saved_pairing()
    {
        _fixture.Tv.InputSwitcher.Result = StepResult.Failed(new StepFailure(FailureKind.TvInputSwitchFailed));

        await _fixture.RunAsync(Mode.Tv);

        _fixture.Store.Current.Pairings.ContainsKey(Key).ShouldBeTrue();
    }

    [Fact]
    public async Task Successful_commands_keep_the_saved_pairing()
    {
        await _fixture.RunAsync(Mode.Tv);

        _fixture.Store.Current.Pairings.ContainsKey(Key).ShouldBeTrue();
    }

    [Fact]
    public async Task Only_the_pairing_of_the_current_platform_and_address_is_removed()
    {
        var other = new PairingKey(TvPlatform.Tizen, SettingsFactory.Ip("192.168.1.42"));
        _fixture.Settings = _fixture.Settings with { Pairings = _fixture.Settings.Pairings.Add(other, new Secret("token")) };
        _fixture.Tv.InputSwitcher.Result = StepResult.Failed(new StepFailure(FailureKind.PairingKeyInvalid));

        await _fixture.RunAsync(Mode.Tv);

        _fixture.Store.Current.Pairings.ContainsKey(other).ShouldBeTrue();
    }
}
