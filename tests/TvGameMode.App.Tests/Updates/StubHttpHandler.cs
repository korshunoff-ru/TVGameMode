using System.Net;

namespace TvGameMode.App.Tests.Updates;

public sealed class StubHttpHandler : HttpMessageHandler
{
    public Dictionary<string, byte[]> Files { get; } = [];

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
        Task.FromResult(Files.TryGetValue(request.RequestUri!.AbsolutePath, out var content)
            ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(content) }
            : new HttpResponseMessage(HttpStatusCode.NotFound));
}
