using System.Collections.Immutable;
using TvGameMode.App.Resources;
using TvGameMode.App.ViewModels.Dashboard;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Security;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Tests.Support;

namespace TvGameMode.App.Tests.Dashboard;

public sealed class HomeFormatterTests
{
    private static readonly AppSettings Settings = SettingsFactory.Configured();

    private static readonly SmartTvSettings SteamLink = new()
    {
        IsEnabled = true,
        Name = "Mi TV",
        Ip = SettingsFactory.Ip("192.168.1.42"),
        UseSteamLink = true,
    };

    private static readonly ImmutableDictionary<PairingKey, Secret> Paired =
        ImmutableDictionary<PairingKey, Secret>.Empty.Add(new PairingKey(SettingsFactory.Ip("192.168.1.42")), new Secret("key"));

    [Theory]
    [InlineData(Topology.Internal, true, false)]
    [InlineData(Topology.External, false, true)]
    [InlineData(Topology.Extend, true, true)]
    [InlineData(Topology.Clone, true, true)]
    public void Lit_screens_follow_the_topology_of_the_active_profile(Topology topology, bool isPcLit, bool isTvLit)
    {
        var settings = Settings with { TvProfile = Settings.TvProfile with { Topology = topology } };

        SceneFormatter.IsLit(settings, Mode.Pc, Mode.Tv).ShouldBe(isPcLit);
        SceneFormatter.IsLit(settings, Mode.Tv, Mode.Tv).ShouldBe(isTvLit);
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void Steam_link_keeps_the_monitor_lit_unless_it_is_turned_off(bool isMonitorOff, bool isPcLit)
    {
        var settings = Settings with { SmartTv = SteamLink with { TurnOffPcMonitor = isMonitorOff } };

        SceneFormatter.IsLit(settings, Mode.Pc, Mode.Tv).ShouldBe(isPcLit);
        SceneFormatter.IsLit(settings, Mode.Tv, Mode.Tv).ShouldBeTrue();
    }

    [Fact]
    public void Caption_shows_the_volume_only_when_the_profile_changes_it()
    {
        var settings = Settings with { TvProfile = Settings.TvProfile with { Volume = SettingsFactory.VolumeLevel(55) } };

        SceneFormatter.CaptionOf(settings, Mode.Tv).ShouldBe("Звук: tv-audio, 55%");
        SceneFormatter.CaptionOf(settings, Mode.Pc).ShouldBe("Звук: pc-audio");
    }

    [Fact]
    public void Promise_names_the_screen_and_the_sound_device()
    {
        var settings = Settings with { Steam = new SteamSettings { BigPicture = false } };

        PromiseFormatter.Of(settings, Mode.Pc).ShouldBe("Картинка перейдёт на tv-monitor, звук на tv-audio.");
    }

    [Fact]
    public void Promise_does_not_repeat_the_name_when_the_sound_belongs_to_the_tv()
    {
        var settings = Settings with { TvProfile = Settings.TvProfile with { Audio = SettingsFactory.Audio("tv-monitor (HDMI)") } };

        PromiseFormatter.Of(settings, Mode.Pc).ShouldBe("Картинка и звук перейдут на tv-monitor, Steam откроется в Big Picture.");
    }

    [Fact]
    public void Promise_of_the_return_lists_only_what_is_enabled()
    {
        var settings = Settings with
        {
            Steam = new SteamSettings { CloseBigPictureOnPc = true },
            SmartTv = SteamLink with { UseSteamLink = false, TurnOffOnPc = true },
        };

        PromiseFormatter.Of(settings, Mode.Tv).ShouldBe("Вернутся pc-monitor и pc-audio, Big Picture закроется, телевизор выключится.");
        PromiseFormatter.Of(Settings with { Steam = new SteamSettings { CloseBigPictureOnPc = false } }, Mode.Tv).ShouldBe("Вернутся pc-monitor и pc-audio.");
    }

    [Fact]
    public void Steam_link_does_not_promise_to_change_screens_or_sound()
    {
        var settings = Settings with { SmartTv = SteamLink, Pairings = Paired };

        PromiseFormatter.Of(settings, Mode.Pc).ShouldBe($"{Strings.PromiseSteamLink}.");
        SceneFormatter.CaptionOf(settings, Mode.Pc).ShouldBe(Strings.SceneUntouched);
        SceneFormatter.NameOf(settings, Mode.Tv).ShouldBe("Mi TV");
    }
}
