using System.Text.Json.Nodes;
using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Config;

public sealed class ConfigMigrator(IEnumerable<IConfigMigration> migrations)
{
    private const string SchemaVersionProperty = "schemaVersion";

    public void Migrate(JsonObject root)
    {
        var version = ReadVersion(root);
        var pending = migrations.Where(migration => migration.FromVersion >= version).OrderBy(migration => migration.FromVersion);
        foreach (var migration in pending)
        {
            migration.Apply(root);
            root[SchemaVersionProperty] = migration.FromVersion + 1;
        }
    }

    private static int ReadVersion(JsonObject root) =>
        root[SchemaVersionProperty] is JsonValue value && value.TryGetValue<int>(out var version)
            ? version
            : Defaults.SchemaVersion;
}
