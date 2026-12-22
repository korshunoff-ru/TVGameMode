using TvGameMode.Core.Ports;
using TvGameMode.Core.Steam;

namespace TvGameMode.Core.Tests.Support.Fakes;

public sealed class FakeStreamProbe : ISteamStreamProbe
{
    private int _sessions;

    public StreamSnapshot? Snapshot { get; set; } = new(null, false);

    public void Start() => Snapshot = new StreamSnapshot($"session {++_sessions}", true);

    public void End() => Snapshot = Snapshot! with { IsStreaming = false };

    public Task<StreamSnapshot?> ReadAsync(CancellationToken cancellationToken) => Task.FromResult(Snapshot);
}
