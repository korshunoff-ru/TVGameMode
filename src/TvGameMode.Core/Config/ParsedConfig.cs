using System.Text.Json.Nodes;
using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Config;

public sealed record ParsedConfig(JsonObject Root, AppSettings Settings, bool WereSecretsReset);
