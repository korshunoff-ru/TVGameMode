using TvGameMode.Core.Domain;
using TvGameMode.Tv.Network.Discovery;
using TvGameMode.Tv.Network.Discovery.Ssdp;
using TvGameMode.Tv.Tests.Support;

namespace TvGameMode.Tv.Tests.Discovery;

public sealed class SsdpTests
{
    private readonly FakeTextHttpClient _http = new();

    [Fact]
    public void Search_request_is_a_multicast_m_search()
    {
        var probe = SsdpSearchRequest.Create();

        probe.Target.ToString().ShouldBe("239.255.255.250:1900");
        System.Text.Encoding.ASCII.GetString(probe.Payload).ShouldStartWith("M-SEARCH * HTTP/1.1\r\n");
    }

    [Fact]
    public void Lg_response_is_classified_as_webos_with_uuid()
    {
        var response = SsdpResponseParser.Parse(FakeDatagramExchange.From("192.168.1.50", RecordedSsdp.LgResponse));

        SsdpTvClassifier.Classify(response!).ShouldBe(TvPlatform.Webos);
        SsdpCandidate.From(response!, TvPlatform.Webos).Uuid.ShouldBe("a9c3c1c2-0f4b-4a2e-8a56-1d2c3e4f5a6b");
    }

    [Fact]
    public void Samsung_response_is_classified_as_tizen()
    {
        var response = SsdpResponseParser.Parse(FakeDatagramExchange.From("192.168.1.60", RecordedSsdp.SamsungResponse));

        SsdpTvClassifier.Classify(response!).ShouldBe(TvPlatform.Tizen);
    }

    [Fact]
    public void Android_tv_chromecast_response_is_classified_as_android()
    {
        var response = SsdpResponseParser.Parse(FakeDatagramExchange.From("192.168.31.190", RecordedSsdp.ChromecastAndroidTvResponse));

        SsdpTvClassifier.Classify(response!).ShouldBe(TvPlatform.Android);
    }

    [Fact]
    public void Router_response_is_not_a_tv()
    {
        var response = SsdpResponseParser.Parse(FakeDatagramExchange.From("192.168.1.1", RecordedSsdp.RouterResponse));

        SsdpTvClassifier.Classify(response!).ShouldBeNull();
    }

    [Fact]
    public void Datagram_that_is_not_an_http_response_is_ignored()
    {
        SsdpResponseParser.Parse(FakeDatagramExchange.From("192.168.1.9", "NOTIFY * HTTP/1.1\r\nNT: upnp:rootdevice\r\n\r\n")).ShouldBeNull();
    }

    [Fact]
    public async Task Scanner_returns_each_tv_once_with_name_from_its_description()
    {
        _http.Responses[RecordedSsdp.LgLocation] = RecordedSsdp.LgDescription;
        _http.Responses[RecordedSsdp.SamsungLocation] = RecordedSsdp.SamsungDescription;
        var exchange = new FakeDatagramExchange(
            FakeDatagramExchange.From("192.168.1.1", RecordedSsdp.RouterResponse),
            FakeDatagramExchange.From("192.168.1.50", RecordedSsdp.LgResponse),
            FakeDatagramExchange.From("192.168.1.50", RecordedSsdp.LgResponse),
            FakeDatagramExchange.From("192.168.1.60", RecordedSsdp.SamsungResponse));

        var found = await new SsdpScanner(exchange, _http).ScanAsync(CancellationToken.None);

        found.Select(tv => (tv.Name, tv.Ip.Value, tv.Platform)).ShouldBe(
        [
            ("[LG] webOS TV OLED55C1", "192.168.1.50", TvPlatform.Webos),
            ("[TV] Samsung Q60 Series (55)", "192.168.1.60", TvPlatform.Tizen),
        ]);
        found.ShouldAllBe(tv => tv.IsOnline);
    }

    [Fact]
    public async Task Scanner_leaves_the_name_empty_when_the_description_is_unavailable()
    {
        var exchange = new FakeDatagramExchange(FakeDatagramExchange.From("192.168.1.50", RecordedSsdp.LgResponse));

        var found = await new SsdpScanner(exchange, _http).ScanAsync(CancellationToken.None);

        found.Single().Name.ShouldBeNull();
    }

    [Fact]
    public void Friendly_name_is_read_from_the_description_and_markup_stays_text()
    {
        UpnpDescriptionParser.FriendlyName("<root><device><friendlyName> Room &lt;b&gt;TV </friendlyName></device></root>")
            .ShouldBe("Room <b>TV");
    }

    [Fact]
    public void Broken_description_gives_no_name()
    {
        UpnpDescriptionParser.FriendlyName("<root><device>").ShouldBeNull();
    }
}
