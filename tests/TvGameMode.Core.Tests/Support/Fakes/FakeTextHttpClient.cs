using TvGameMode.Core.Ports;

namespace TvGameMode.Core.Tests.Support.Fakes;

public sealed class FakeTextHttpClient : ITextHttpClient
{
    public string? Response { get; set; }

    public List<Uri> Requested { get; } = [];

    public Task<string?> GetAsync(Uri uri, CancellationToken cancellationToken)
    {
        Requested.Add(uri);
        return Task.FromResult(Response);
    }
}
