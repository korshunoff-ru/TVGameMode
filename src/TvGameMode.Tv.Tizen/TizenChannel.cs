using System.Text.Json.Nodes;
using TvGameMode.Tv.Network.WebSockets;

namespace TvGameMode.Tv.Tizen;

public sealed class TizenChannel(ITvWebSocket socket) : IAsyncDisposable
{
    public async Task<TizenChannelState> AwaitConnectionAsync(CancellationToken cancellationToken)
    {
        while (await socket.ReceiveAsync(cancellationToken).ConfigureAwait(false) is { } text)
        {
            if (TizenMessage.Parse(text) is { } message && StateOf(message) is { } state)
                return state;
        }

        return new TizenChannelState(TizenChannelStatus.Closed);
    }

    public Task<bool> TrySendKeyAsync(string key, CancellationToken cancellationToken) =>
        socket.TrySendAsync(KeyMessage(key), cancellationToken);

    public ValueTask DisposeAsync() => socket.DisposeAsync();

    private static TizenChannelState? StateOf(TizenMessage message) =>
        message.Event switch
        {
            TizenProtocol.ConnectEvent => new TizenChannelState(TizenChannelStatus.Connected, message.Token),
            TizenProtocol.UnauthorizedEvent => new TizenChannelState(TizenChannelStatus.Unauthorized),
            TizenProtocol.TimeOutEvent => new TizenChannelState(TizenChannelStatus.TimedOut),
            _ => null,
        };

    private static string KeyMessage(string key) =>
        new JsonObject
        {
            ["method"] = "ms.remote.control",
            ["params"] = new JsonObject
            {
                ["Cmd"] = "Click",
                ["DataOfCmd"] = key,
                ["Option"] = "false",
                ["TypeOfRemote"] = "SendRemoteKey",
            },
        }.ToJsonString();
}
