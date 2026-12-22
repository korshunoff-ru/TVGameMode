using System.Text.Json.Nodes;
using TvGameMode.Core.Security;

namespace TvGameMode.Tv.WebOs;

public static class WebOsMessages
{
    private const string PromptPairing = "PROMPT";
    private const string ManifestAppVersion = "1.0";
    private const int ManifestVersion = 1;

    private static readonly string[] Permissions = ["LAUNCH", "CONTROL_POWER", "CONTROL_INPUT_TV", "READ_INSTALLED_APPS", "READ_RUNNING_APPS"];

    public static string Register(Secret? clientKey)
    {
        var payload = new JsonObject
        {
            ["forcePairing"] = false,
            ["pairingType"] = PromptPairing,
            ["manifest"] = Manifest(),
        };
        if (clientKey is { } key)
            payload["client-key"] = key.Value;

        return Envelope(WebOsProtocol.RegisterType, WebOsProtocol.RegisterId, payload).ToJsonString();
    }

    public static string Request(string id, WebOsCommand command)
    {
        var message = Envelope(WebOsProtocol.RequestType, id, command.Payload);
        message["uri"] = command.Uri;
        return message.ToJsonString();
    }

    private static JsonObject Envelope(string type, string id, JsonObject? payload) =>
        new()
        {
            ["type"] = type,
            ["id"] = id,
            ["payload"] = payload,
        };

    private static JsonObject Manifest() =>
        new()
        {
            ["manifestVersion"] = ManifestVersion,
            ["appVersion"] = ManifestAppVersion,
            ["permissions"] = new JsonArray([.. Permissions.Select(permission => (JsonNode)JsonValue.Create(permission))]),
        };
}
