namespace TvGameMode.Tv.Network.Http;

public interface ITextHttpClient
{
    Task<string?> GetAsync(Uri uri, CancellationToken cancellationToken);
}
