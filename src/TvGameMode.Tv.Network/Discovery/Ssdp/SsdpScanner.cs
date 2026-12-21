using TvGameMode.Core.Tv;
using TvGameMode.Tv.Network.Http;

namespace TvGameMode.Tv.Network.Discovery.Ssdp;

public sealed class SsdpScanner(IDatagramExchange exchange, ITextHttpClient http)
{
    private const int WindowSeconds = 3;

    private static readonly TimeSpan Window = TimeSpan.FromSeconds(WindowSeconds);

    public async Task<IReadOnlyList<DiscoveredTv>> ScanAsync(CancellationToken cancellationToken)
    {
        var candidates = await CollectAsync(cancellationToken).ConfigureAwait(false);
        return await Task.WhenAll(candidates.Select(candidate => DescribeAsync(candidate, cancellationToken))).ConfigureAwait(false);
    }

    private async Task<List<SsdpCandidate>> CollectAsync(CancellationToken cancellationToken)
    {
        var candidates = new Dictionary<string, SsdpCandidate>();
        await foreach (var datagram in exchange.ExchangeAsync(SsdpSearchRequest.Create(), Window, cancellationToken).ConfigureAwait(false))
        {
            if (SsdpResponseParser.Parse(datagram) is { } response && SsdpTvClassifier.Classify(response) is { } platform)
                candidates.TryAdd(response.Source.Value, SsdpCandidate.From(response, platform));
        }

        return [.. candidates.Values];
    }

    private async Task<DiscoveredTv> DescribeAsync(SsdpCandidate candidate, CancellationToken cancellationToken)
    {
        var name = await FriendlyNameAsync(candidate, cancellationToken).ConfigureAwait(false);
        return new DiscoveredTv(name ?? candidate.Ip.Value, candidate.Ip, candidate.Platform, candidate.Uuid, IsOnline: true);
    }

    private async Task<string?> FriendlyNameAsync(SsdpCandidate candidate, CancellationToken cancellationToken)
    {
        if (candidate.DescriptionLocation is null)
            return null;

        var xml = await http.GetAsync(candidate.DescriptionLocation, cancellationToken).ConfigureAwait(false);
        return xml is null ? null : UpnpDescriptionParser.FriendlyName(xml);
    }
}
