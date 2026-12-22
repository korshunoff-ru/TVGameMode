using TvGameMode.App.Tests.Support;
using TvGameMode.App.ViewModels.SmartTv;
using TvGameMode.Core.Results;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Tests.Support;
using TvGameMode.Core.Tv;

namespace TvGameMode.App.Tests.SmartTv;

public sealed class TvConnectionViewModelTests : IDisposable
{
    private static readonly DiscoveredTv XiaomiTv = new("Mi TV 4S", SettingsFactory.Ip("192.168.1.77"), "uuid-xiaomi", true);

    private readonly ShellFixture _fixture = new();

    public void Dispose() => _fixture.Dispose();

    private TvConnectionViewModel Connection => _fixture.TvConnection;

    [Fact]
    public async Task Without_a_chosen_tv_the_search_is_offered()
    {
        await ForgetTvAsync();

        Connection.Stage.ShouldBe(TvConnectionStage.Disconnected);
    }

    [Fact]
    public async Task Finished_search_shows_what_was_found()
    {
        await ForgetTvAsync();
        _fixture.Discovery.Discovered = [XiaomiTv];

        await Connection.FindCommand.ExecuteAsync(null);

        Connection.Stage.ShouldBe(TvConnectionStage.Found);
        Connection.Discovery.Cards.ShouldHaveSingleItem();
    }

    [Fact]
    public async Task Chosen_tv_asks_for_the_platform_tools_first()
    {
        await FindAndChooseAsync();

        Connection.Stage.ShouldBe(TvConnectionStage.PlatformTools);
    }

    [Fact]
    public async Task Downloaded_platform_tools_lead_to_the_pairing_code()
    {
        DenyAccess();
        await FindAndChooseAsync();

        await Connection.AdbTools.DownloadCommand.ExecuteAsync(null);

        Connection.Stage.ShouldBe(TvConnectionStage.Pairing);
    }

    [Fact]
    public async Task Successful_pairing_connects_the_chosen_tv()
    {
        _fixture.Toolchain.IsDefaultInstalled = true;
        DenyAccess();
        await FindAndChooseAsync();
        _fixture.Coordinator.Switch.Tv.PairingControl.Outcome = Result.Ok(new PairingGrant(null));

        await Connection.Pairing.PairWithoutCodeCommand.ExecuteAsync(null);

        Connection.Stage.ShouldBe(TvConnectionStage.Connected);
        Connection.TvName.ShouldBe("Mi TV 4S");
        _fixture.Coordinator.Store.Current.SmartTv.IsEnabled.ShouldBeTrue();
    }

    [Fact]
    public async Task Disconnecting_forgets_the_authorization_and_turning_the_tv_off()
    {
        await _fixture.ConnectTvAsync();
        _fixture.BackToPc.TurnTvOff = true;

        Connection.DisconnectCommand.Execute(null);

        Connection.IsConnected.ShouldBeFalse();
        _fixture.Coordinator.Store.Current.Pairings.ShouldBeEmpty();
        _fixture.Coordinator.Store.Current.SmartTv.TurnOffOnPc.ShouldBeFalse();
    }

    [Fact]
    public async Task Address_entered_by_hand_must_be_valid_to_continue()
    {
        await ForgetTvAsync();
        Connection.ToggleManualCommand.Execute(null);
        Connection.Parameters.Ip = "192.168";

        Connection.ContinueCommand.Execute(null);

        Connection.Stage.ShouldBe(TvConnectionStage.Disconnected);
        Connection.IsManualOpen.ShouldBeTrue();
        Connection.Parameters.IpError.ShouldNotBeNull();
    }

    [Fact]
    public async Task Address_entered_by_hand_continues_to_the_connection_without_a_mac()
    {
        DenyAccess();
        await ForgetTvAsync();
        _fixture.Toolchain.IsDefaultInstalled = true;
        Connection.Parameters.Ip = "192.168.1.77";

        await Connection.ContinueCommand.ExecuteAsync(null);

        Connection.Stage.ShouldBe(TvConnectionStage.Pairing);
    }

    [Fact]
    public async Task Tv_that_already_allows_this_computer_connects_without_a_code()
    {
        _fixture.Toolchain.IsDefaultInstalled = true;

        await FindAndChooseAsync();

        Connection.Stage.ShouldBe(TvConnectionStage.Connected);
        _fixture.Coordinator.Switch.Tv.PairingControl.Requests.ShouldHaveSingleItem().Code.ShouldBeNull();
    }

    [Fact]
    public async Task Tv_that_does_not_allow_this_computer_asks_for_a_code_without_an_error()
    {
        _fixture.Toolchain.IsDefaultInstalled = true;
        DenyAccess();

        await FindAndChooseAsync();

        Connection.Stage.ShouldBe(TvConnectionStage.Pairing);
        Connection.Pairing.FailureText.ShouldBeNull();
        Connection.Pairing.AdbPairingCodeError.ShouldBeNull();
    }

    [Fact]
    public async Task Access_is_checked_right_after_the_platform_tools_are_downloaded()
    {
        await FindAndChooseAsync();

        await Connection.AdbTools.DownloadCommand.ExecuteAsync(null);

        Connection.Stage.ShouldBe(TvConnectionStage.Connected);
    }

    private void DenyAccess() =>
        _fixture.Coordinator.Switch.Tv.PairingControl.Outcome = Result.Fail<PairingGrant>(new StepFailure(FailureKind.AdbPairingFailed));

    private async Task FindAndChooseAsync()
    {
        await ForgetTvAsync();
        _fixture.Discovery.Discovered = [XiaomiTv];
        await Connection.FindCommand.ExecuteAsync(null);
        await Connection.ChooseCommand.ExecuteAsync(Connection.Discovery.Cards[0]);
    }

    private Task ForgetTvAsync() =>
        _fixture.Coordinator.Store.UpdateAsync(settings => settings with { SmartTv = new SmartTvSettings() }, CancellationToken.None);
}
