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
    public void Android_tv_chromecast_response_is_classified_as_android()
    {
        var response = SsdpResponseParser.Parse(FakeDatagramExchange.From("192.168.31.190", RecordedSsdp.ChromecastAndroidTvResponse));

        SsdpTvClassifier.IsAndroidTv(response!).ShouldBeTrue();
        SsdpCandidate.From(response!).Uuid.ShouldBe("0e7a1b2c-3d4e-4f50-8a61-72b3c4d5e6f7");
    }

    [Fact]
    public void Router_response_is_not_a_tv()
    {
        var response = SsdpResponseParser.Parse(FakeDatagramExchange.From("192.168.1.1", RecordedSsdp.RouterResponse));

        SsdpTvClassifier.IsAndroidTv(response!).ShouldBeFalse();
    }

    [Fact]
    public void Datagram_that_is_not_an_http_response_is_ignored()
    {
        SsdpResponseParser.Parse(FakeDatagramExchange.From("192.168.1.9", "NOTIFY * HTTP/1.1\r\nNT: upnp:rootdevice\r\n\r\n")).ShouldBeNull();
    }

    [Fact]
    public async Task Scanner_returns_each_tv_once_with_name_from_its_description()
    {
        _http.Responses[RecordedSsdp.AndroidTvLocation] = RecordedSsdp.AndroidTvDescription;
        var exchange = new FakeDatagramExchange(
            FakeDatagramExchange.From("192.168.1.1", RecordedSsdp.RouterResponse),
            FakeDatagramExchange.From("192.168.31.190", RecordedSsdp.ChromecastAndroidTvResponse),
            FakeDatagramExchange.From("192.168.31.190", RecordedSsdp.ChromecastAndroidTvResponse));

        var found = await new SsdpScanner(exchange, _http).ScanAsync(CancellationToken.None);

        var tv = found.ShouldHaveSingleItem();
        (tv.Name, tv.Ip.Value, tv.IsOnline).ShouldBe(("Living room TV", "192.168.31.190", true));
    }

    [Fact]
    public async Task Scanner_leaves_the_name_empty_when_the_description_is_unavailable()
    {
        var exchange = new FakeDatagramExchange(FakeDatagramExchange.From("192.168.31.190", RecordedSsdp.ChromecastAndroidTvResponse));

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
