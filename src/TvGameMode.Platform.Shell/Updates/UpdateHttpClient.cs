using System.Text;

namespace TvGameMode.Platform.Shell.Updates;

public sealed class UpdateHttpClient(HttpClient client, TimeProvider time)
{
    private const string UserAgent = "TvGameMode";
    private static readonly TimeSpan TextTimeout = TimeSpan.FromSeconds(20);
    private static readonly TimeSpan FileTimeout = TimeSpan.FromMinutes(15);

    public async Task<string?> GetTextAsync(Uri address, CancellationToken cancellationToken)
    {
        using var destination = new MemoryStream();
        return await CopyAsync(new HttpDownload(address, destination, TextTimeout), cancellationToken).ConfigureAwait(false)
            ? Encoding.UTF8.GetString(destination.ToArray())
            : null;
    }

    public async Task<bool> DownloadAsync(Uri address, Stream destination, CancellationToken cancellationToken) =>
        await CopyAsync(new HttpDownload(address, destination, FileTimeout), cancellationToken).ConfigureAwait(false);

    private async Task<bool> CopyAsync(HttpDownload download, CancellationToken cancellationToken)
    {
        using var timeout = new CancellationTokenSource(download.Timeout, time);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeout.Token);
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, download.Address);
            request.Headers.UserAgent.ParseAdd(UserAgent);
            using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, linked.Token).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();
            await response.Content.CopyToAsync(download.Destination, linked.Token).ConfigureAwait(false);
            return true;
        }
        catch (Exception exception) when (exception is HttpRequestException or IOException)
        {
            return false;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return false;
        }
    }
}
