using System.Text.Json;
using System.Text.Json.Nodes;
using TvGameMode.Core.Config.Mappers;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Config;

public sealed class ConfigCodec(ConfigMigrator migrator, ISecretProtector protector)
{
    private static readonly JsonSerializerOptions IndentedOptions = new() { WriteIndented = true };

    public static string ToText(JsonObject root) => root.ToJsonString(IndentedOptions);

    public bool TryParse(string text, out ParsedConfig parsed)
    {
        parsed = null!;
        try
        {
            return TryBuild(text, out parsed);
        }
        catch (JsonException)
        {
            return false;
        }
    }

    public JsonObject BuildRoot(AppSettings settings, JsonObject loadedRoot)
    {
        var secrets = PairingSecretsCodec.Encode(settings.Pairings, protector);
        var document = SettingsDocumentMapper.ToDocument(settings, secrets);
        var root = JsonSerializer.SerializeToNode(document, ConfigJsonContext.Default.ConfigDocument)!.AsObject();
        UnknownFieldPreserver.CopyMissing(loadedRoot, root);
        return root;
    }

    private bool TryBuild(string text, out ParsedConfig parsed)
    {
        parsed = null!;
        if (JsonNode.Parse(text) is not JsonObject root)
            return false;

        migrator.Migrate(root);
        var document = root.Deserialize(ConfigJsonContext.Default.ConfigDocument);
        if (document is null)
            return false;

        var wereSecretsReset = !PairingSecretsCodec.TryDecode(document.Secrets, protector, out var pairings);
        parsed = new ParsedConfig(root, SettingsDocumentMapper.ToSettings(document, pairings), wereSecretsReset);
        return true;
    }
}
