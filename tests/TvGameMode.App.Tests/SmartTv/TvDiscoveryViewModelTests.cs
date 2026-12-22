using TvGameMode.App.Resources;
using TvGameMode.App.Tests.Support;
using TvGameMode.App.ViewModels.SmartTv;
using TvGameMode.App.ViewModels.Toasts;
using TvGameMode.Core.Tests.Support;
using TvGameMode.Core.Tv;

namespace TvGameMode.App.Tests.SmartTv;

public sealed class TvDiscoveryViewModelTests : IDisposable
{
    private static readonly DiscoveredTv XiaomiTv = new("Mi TV 4S", SettingsFactory.Ip("192.168.1.77"), "uuid-xiaomi", true);
    private static readonly DiscoveredTv SonyTv = new("Bravia TV", SettingsFactory.Ip("192.168.1.78"), "uuid-sony", false);

    private readonly ShellFixture _fixture = new();

    public TvDiscoveryViewModelTests() => _fixture.Pages.OpenSettings(null);

    public void Dispose() => _fixture.Dispose();

    private Task ScanAsync() => _fixture.SmartTv.Discovery.ScanCommand.ExecuteAsync(null);

    [Fact]
    public void Before_the_first_scan_a_hint_is_shown_instead_of_cards()
    {
        _fixture.SmartTv.Discovery.HintText.ShouldBe(Strings.SmartTvScanHint);
        _fixture.SmartTv.Discovery.Cards.ShouldBeEmpty();
    }

    [Fact]
    public async Task Scan_lists_every_found_tv_with_its_status_and_address()
    {
        _fixture.Discovery.Discovered = [XiaomiTv, SonyTv];

        await ScanAsync();

        var cards = _fixture.SmartTv.Discovery.Cards;
        cards.Select(card => card.Name).ShouldBe(["Mi TV 4S", "Bravia TV"]);
        cards[0].Address.ShouldBe("192.168.1.77");
        cards[0].StatusText.ShouldBe(Strings.TvStatusOnline);
        cards[1].StatusText.ShouldBe(Strings.TvStatusOffline);
        _fixture.SmartTv.Discovery.HintText.ShouldBeNull();
    }

    [Fact]
    public async Task Card_of_a_tv_without_a_name_is_titled_by_its_address()
    {
        _fixture.Discovery.Discovered = [XiaomiTv with { Name = null }];

        await ScanAsync();

        var card = _fixture.SmartTv.Discovery.Cards.Single();
        card.Name.ShouldBe("ТВ 192.168.1.77");
        card.Address.ShouldBe("192.168.1.77");
    }

    [Fact]
    public async Task Choosing_a_tv_without_a_name_keeps_it_unnamed_in_the_draft_and_shows_the_address_name()
    {
        _fixture.Discovery.Discovered = [XiaomiTv with { Name = null }];
        await ScanAsync();

        await _fixture.SmartTv.Discovery.SelectCommand.ExecuteAsync(_fixture.SmartTv.Discovery.Cards[0]);

        _fixture.Session.Current.SmartTv.Name.ShouldBeNull();
        TvDisplayName.Of(_fixture.Session.Current.SmartTv).ShouldBe("ТВ 192.168.1.77");
        _fixture.SmartTv.Discovery.Cards[0].IsSelected.ShouldBeTrue();
    }

    [Fact]
    public async Task Scan_without_results_explains_that_nothing_was_found()
    {
        await ScanAsync();

        _fixture.SmartTv.Discovery.HintText.ShouldBe(Strings.SmartTvScanEmpty);
        _fixture.Toasts.Toasts.Single().Kind.ShouldBe(ToastKind.Success);
    }

    [Fact]
    public async Task Choosing_a_card_fills_name_address_uuid_and_mac()
    {
        _fixture.Discovery.Discovered = [XiaomiTv];
        _fixture.Discovery.ResolvedMac = SettingsFactory.Mac("11:22:33:44:55:66");
        await ScanAsync();

        await _fixture.SmartTv.Discovery.SelectCommand.ExecuteAsync(_fixture.SmartTv.Discovery.Cards[0]);

        var tv = _fixture.Session.Current.SmartTv;
        tv.Name.ShouldBe("Mi TV 4S");
        tv.Ip.ShouldBe(XiaomiTv.Ip);
        tv.Uuid.ShouldBe("uuid-xiaomi");
        _fixture.SmartTv.Mac.ShouldBe("11:22:33:44:55:66");
        _fixture.SmartTv.Ip.ShouldBe("192.168.1.77");
        _fixture.SmartTv.Discovery.Cards[0].IsSelected.ShouldBeTrue();
    }

    [Fact]
    public async Task Choosing_a_tv_without_a_known_mac_clears_the_mac_and_asks_for_manual_input()
    {
        _fixture.Discovery.Discovered = [SonyTv];
        _fixture.Discovery.ResolvedMac = null;
        await ScanAsync();
        _fixture.Toasts.Toasts.Clear();

        await _fixture.SmartTv.Discovery.SelectCommand.ExecuteAsync(_fixture.SmartTv.Discovery.Cards[0]);

        _fixture.SmartTv.Mac.ShouldBeEmpty();
        _fixture.Session.Current.SmartTv.Mac.ShouldBeNull();
        _fixture.Toasts.Toasts.Single().Title.ShouldBe(Strings.ToastMacNotFoundTitle);
    }

    [Fact]
    public async Task Choosing_a_card_selects_only_that_card()
    {
        _fixture.Discovery.Discovered = [XiaomiTv, SonyTv];
        await ScanAsync();

        await _fixture.SmartTv.Discovery.SelectCommand.ExecuteAsync(_fixture.SmartTv.Discovery.Cards[1]);

        _fixture.SmartTv.Discovery.Cards.Select(card => card.IsSelected).ShouldBe([false, true]);
    }

    [Fact]
    public async Task Editing_the_ip_by_hand_deselects_the_card()
    {
        _fixture.Discovery.Discovered = [XiaomiTv];
        await ScanAsync();
        await _fixture.SmartTv.Discovery.SelectCommand.ExecuteAsync(_fixture.SmartTv.Discovery.Cards[0]);

        _fixture.SmartTv.Ip = "192.168.1.99";

        _fixture.SmartTv.Discovery.Cards[0].IsSelected.ShouldBeFalse();
    }
}
