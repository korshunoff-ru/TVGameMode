namespace TvGameMode.Core.Ports;

public interface ITextHttpClient
{
    Task<string?> GetAsync(Uri uri, CancellationToken cancellationToken);
}
