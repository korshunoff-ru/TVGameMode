using TvGameMode.App.Resources;
using TvGameMode.App.Tests.Support;
using TvGameMode.App.ViewModels.Settings;

namespace TvGameMode.App.Tests.Settings;

public sealed class PlayOnTvViewModelTests : IDisposable
{
    private readonly ShellFixture _fixture = new();

    public PlayOnTvViewModelTests() => _fixture.Pages.OpenSettings(null);

    public void Dispose() => _fixture.Dispose();

    [Fact]
    public void Steam_link_hides_the_settings_it_does_not_use_on_both_pages()
    {
        _fixture.PlayOnTv.UseSteamLink = true;

        _fixture.PlayOnTv.UsesHdmi.ShouldBeFalse();
        _fixture.BackToPc.UsesHdmi.ShouldBeFalse();
        _fixture.PlayOnTv.MethodHint.ShouldBe(Strings.MethodSteamLinkHint);
    }

    [Fact]
    public void Steam_link_without_a_connected_tv_leads_to_the_connection_page()
    {
        _fixture.PlayOnTv.UseSteamLink = true;
        _fixture.PlayOnTv.NeedsConnection.ShouldBeTrue();

        _fixture.PlayOnTv.ConnectCommand.Execute(null);

        _fixture.Settings.SelectedPage.ShouldBe(SettingsPage.TvConnection);
    }

    [Fact]
    public async Task Connected_tv_needs_no_connection()
    {
        await _fixture.ConnectTvAsync();

        _fixture.PlayOnTv.UseSteamLink = true;

        _fixture.PlayOnTv.NeedsConnection.ShouldBeFalse();
    }

    [Fact]
    public void Steam_toggles_of_both_pages_are_stored()
    {
        _fixture.PlayOnTv.StartSteamIfClosed = false;
        _fixture.PlayOnTv.BigPicture = false;
        _fixture.BackToPc.CloseBigPicture = true;

        var steam = _fixture.Coordinator.Store.Current.Steam;
        steam.StartIfClosed.ShouldBeFalse();
        steam.BigPicture.ShouldBeFalse();
        steam.CloseBigPictureOnPc.ShouldBeTrue();
    }

    [Fact]
    public async Task Turning_the_tv_off_is_explained_until_the_tv_is_connected()
    {
        _fixture.BackToPc.TurnTvOffHint.ShouldBe(Strings.TurnTvOffNeedsConnection);

        await _fixture.ConnectTvAsync();

        _fixture.BackToPc.IsTvConnected.ShouldBeTrue();
        _fixture.BackToPc.TurnTvOffHint.ShouldBeNull();
    }
}
