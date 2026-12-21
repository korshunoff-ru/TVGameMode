using System.Text.Json.Nodes;

namespace TvGameMode.Core.Config;

public interface IConfigMigration
{
    int FromVersion { get; }

    void Apply(JsonObject root);
}
