using System.Collections.Immutable;
using System.Text.Json;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Security;
using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Config;

internal static class PairingSecretsCodec
{
    public static string? Encode(ImmutableDictionary<PairingKey, Secret> pairings, ISecretProtector protector)
    {
        if (pairings.IsEmpty)
            return null;

        var entries = pairings.ToDictionary(pair => pair.Key.ToString(), pair => pair.Value.Value);
        var json = JsonSerializer.Serialize(entries, ConfigJsonContext.Default.DictionaryStringString);
        return protector.Protect(json);
    }

    public static bool TryDecode(string? protectedText, ISecretProtector protector, out ImmutableDictionary<PairingKey, Secret> pairings)
    {
        pairings = ImmutableDictionary<PairingKey, Secret>.Empty;
        if (string.IsNullOrEmpty(protectedText))
            return true;

        if (!protector.TryUnprotect(protectedText, out var json))
            return false;

        return TryRead(json, out pairings);
    }

    private static bool TryRead(string json, out ImmutableDictionary<PairingKey, Secret> pairings)
    {
        pairings = ImmutableDictionary<PairingKey, Secret>.Empty;
        try
        {
            var entries = JsonSerializer.Deserialize(json, ConfigJsonContext.Default.DictionaryStringString);
            pairings = ToPairings(entries ?? []);
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private static ImmutableDictionary<PairingKey, Secret> ToPairings(Dictionary<string, string> entries)
    {
        var builder = ImmutableDictionary.CreateBuilder<PairingKey, Secret>();
        foreach (var (text, value) in entries)
        {
            if (PairingKey.TryParse(text, out var key))
                builder[key] = new Secret(value);
        }

        return builder.ToImmutable();
    }
}
