using System.Text.Json.Nodes;

namespace TvGameMode.Core.Config;

internal static class UnknownFieldPreserver
{
    public static void CopyMissing(JsonObject source, JsonObject target)
    {
        foreach (var (name, sourceValue) in source)
            CopyProperty(name, sourceValue, target);
    }

    private static void CopyProperty(string name, JsonNode? sourceValue, JsonObject target)
    {
        if (!target.ContainsKey(name))
            target[name] = sourceValue?.DeepClone();
        else if (sourceValue is JsonObject sourceObject && target[name] is JsonObject targetObject)
            CopyMissing(sourceObject, targetObject);
    }
}
