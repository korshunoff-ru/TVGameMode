using TvGameMode.Tv.Network.Http;

namespace TvGameMode.Tv.Tests.Support;

public sealed class FakeTextHttpClient : ITextHttpClient
{
    public Dictionary<string, string> Responses { get; } = [];

    public Task<string?> GetAsync(Uri uri, CancellationToken cancellationToken) =>
        Task.FromResult(Responses.TryGetValue(uri.ToString(), out var body) ? body : null);
}
