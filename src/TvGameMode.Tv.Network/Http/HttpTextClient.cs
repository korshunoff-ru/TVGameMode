using TvGameMode.Core.Ports;
namespace TvGameMode.Tv.Network.Http;

public sealed class HttpTextClient(HttpClient client, TimeProvider time) : ITextHttpClient
{
    private const int RequestTimeoutMilliseconds = 1000;

    private static readonly TimeSpan RequestTimeout = TimeSpan.FromMilliseconds(RequestTimeoutMilliseconds);

    public async Task<string?> GetAsync(Uri uri, CancellationToken cancellationToken)
    {
        using var timeout = new CancellationTokenSource(RequestTimeout, time);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeout.Token);
        try
        {
            return await client.GetStringAsync(uri, linked.Token).ConfigureAwait(false);
        }
        catch (HttpRequestException)
        {
            return null;
        }
        catch (OperationCanceledException) when (timeout.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
        {
            return null;
        }
    }
}
