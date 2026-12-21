namespace TvGameMode.Tv.AndroidAdb.PlatformTools;

public sealed class HttpPackageDownloader(HttpClient client) : IPackageDownloader
{
    public async Task<bool> DownloadAsync(Uri source, Stream destination, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await client.GetAsync(source, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();
            await response.Content.CopyToAsync(destination, cancellationToken).ConfigureAwait(false);
            return true;
        }
        catch (HttpRequestException)
        {
            return false;
        }
    }
}
