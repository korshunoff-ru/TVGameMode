using System.Text.Json;
using System.Text.Json.Nodes;

namespace TvGameMode.Tv.Tizen;

public sealed record TizenMessage(string Event, string? Token)
{
    public static TizenMessage? Parse(string text)
    {
        try
        {
            return JsonNode.Parse(text) is JsonObject root && root["event"]?.GetValue<string>() is { } name
                ? new TizenMessage(name, root["data"]?["token"]?.GetValue<string>())
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
