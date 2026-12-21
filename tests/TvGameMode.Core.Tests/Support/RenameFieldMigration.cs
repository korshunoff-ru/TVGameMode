using System.Text.Json.Nodes;
using TvGameMode.Core.Config;

namespace TvGameMode.Core.Tests.Support;

public sealed class RenameFieldMigration(int fromVersion, string oldName, string newName) : IConfigMigration
{
    public int FromVersion => fromVersion;

    public void Apply(JsonObject root)
    {
        if (root.Remove(oldName, out var value))
            root[newName] = value;
    }
}
