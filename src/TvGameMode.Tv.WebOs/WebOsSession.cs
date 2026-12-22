using TvGameMode.Core.Ports;
using TvGameMode.Core.Security;

namespace TvGameMode.Tv.WebOs;

public sealed class WebOsSession(ITvWebSocket socket) : IAsyncDisposable
{
    private const string PromptPairing = "PROMPT";

    private int _requestCounter;

    public async Task<WebOsRegistration> RegisterAsync(Secret? clientKey, CancellationToken cancellationToken)
    {
        if (!await socket.TrySendAsync(WebOsMessages.Register(clientKey), cancellationToken).ConfigureAwait(false))
            return WebOsRegistration.Closed;

        return await AwaitRegistrationAsync(stopAtPrompt: true, cancellationToken).ConfigureAwait(false);
    }

    public Task<WebOsRegistration> AwaitApprovalAsync(CancellationToken cancellationToken) =>
        AwaitRegistrationAsync(stopAtPrompt: false, cancellationToken);

    public async Task<WebOsResponse> RequestAsync(WebOsCommand command, CancellationToken cancellationToken)
    {
        var id = $"{WebOsProtocol.RequestIdPrefix}{++_requestCounter}";
        if (!await socket.TrySendAsync(WebOsMessages.Request(id, command), cancellationToken).ConfigureAwait(false))
            return new WebOsResponse(WebOsReply.Closed);

        return await AwaitReplyAsync(id, cancellationToken).ConfigureAwait(false);
    }

    public ValueTask DisposeAsync() => socket.DisposeAsync();

    private async Task<WebOsRegistration> AwaitRegistrationAsync(bool stopAtPrompt, CancellationToken cancellationToken)
    {
        while (await socket.ReceiveAsync(cancellationToken).ConfigureAwait(false) is { } text)
        {
            var registration = WebOsMessage.Parse(text) is { Id: WebOsProtocol.RegisterId } message ? Interpret(message, stopAtPrompt) : null;
            if (registration is not null)
                return registration;
        }

        return WebOsRegistration.Closed;
    }

    private async Task<WebOsResponse> AwaitReplyAsync(string id, CancellationToken cancellationToken)
    {
        while (await socket.ReceiveAsync(cancellationToken).ConfigureAwait(false) is { } text)
        {
            if (WebOsMessage.Parse(text) is { } message && message.Id == id && ReplyTo(message) is { } reply)
                return new WebOsResponse(reply, message.AppId);
        }

        return new WebOsResponse(WebOsReply.Closed);
    }

    private static WebOsRegistration? Interpret(WebOsMessage message, bool stopAtPrompt) =>
        message.Type switch
        {
            WebOsProtocol.RegisteredType => WebOsRegistration.Registered(message.ClientKey),
            WebOsProtocol.ErrorType => WebOsRegistration.Rejected,
            WebOsProtocol.ResponseType when stopAtPrompt && message.PairingType == PromptPairing => WebOsRegistration.PromptShown,
            _ => null,
        };

    private static WebOsReply? ReplyTo(WebOsMessage message) =>
        message.Type switch
        {
            WebOsProtocol.ResponseType => message.ReturnValue == false ? WebOsReply.Failed : WebOsReply.Succeeded,
            WebOsProtocol.ErrorType => WebOsReply.Failed,
            _ => null,
        };
}
