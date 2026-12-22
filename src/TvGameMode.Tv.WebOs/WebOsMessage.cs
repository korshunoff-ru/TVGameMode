using System.Text.Json;
using System.Text.Json.Nodes;

namespace TvGameMode.Tv.WebOs;

public sealed record WebOsMessage(string Type, string? Id, string? ClientKey, string? PairingType, bool? ReturnValue, string? AppId)
{
    public static WebOsMessage? Parse(string text)
    {
        try
        {
            return JsonNode.Parse(text) is JsonObject root ? From(root) : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static WebOsMessage? From(JsonObject root)
    {
        if (root["type"]?.GetValue<string>() is not { } type)
            return null;

        var payload = root["payload"] as JsonObject;
        return new WebOsMessage(
            type,
            root["id"]?.GetValue<string>(),
            payload?["client-key"]?.GetValue<string>(),
            payload?["pairingType"]?.GetValue<string>(),
            payload?["returnValue"]?.GetValue<bool>(),
            payload?["appId"]?.GetValue<string>());
    }
}
