using Shouldly;
using TvGameMode.App.Resources;
using TvGameMode.App.Tests.Support;

namespace TvGameMode.App.Tests.Settings;

public sealed class SteamLinkGroupingTests : IDisposable
{
    private readonly ShellFixture _fixture = new();

    public void Dispose() => _fixture.Dispose();

    [Fact]
    public void Choosing_steam_link_turns_off_the_settings_it_does_not_use()
    {
        _fixture.SmartTv.IsEnabled = true;
        _fixture.SmartTv.Ip = "192.168.1.42";

        _fixture.SmartTv.UseSteamLink = true;

        _fixture.SmartTv.UsesHdmi.ShouldBeFalse();
        _fixture.ScreensAndAudio.IsUnused.ShouldBeTrue();
        _fixture.General.IsBigPictureUsed.ShouldBeFalse();
        _fixture.General.BigPictureDisabledReason.ShouldBe(Strings.UnusedWithSteamLink);
    }

    [Fact]
    public void Picture_over_hdmi_keeps_every_setting_available()
    {
        _fixture.SmartTv.IsEnabled = true;
        _fixture.SmartTv.Ip = "192.168.1.42";

        _fixture.SmartTv.UseSteamLink = false;

        _fixture.SmartTv.UsesHdmi.ShouldBeTrue();
        _fixture.ScreensAndAudio.IsUsed.ShouldBeTrue();
        _fixture.General.BigPictureDisabledReason.ShouldBeNull();
    }
}
