using System.Text.Json.Serialization;
using TvGameMode.Core.Config.Documents;

namespace TvGameMode.Core.Config;

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(ConfigDocument))]
[JsonSerializable(typeof(Dictionary<string, string>))]
internal sealed partial class ConfigJsonContext : JsonSerializerContext;
