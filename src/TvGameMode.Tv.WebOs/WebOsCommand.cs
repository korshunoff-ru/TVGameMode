using System.Text.Json.Nodes;
using TvGameMode.Core.Results;

namespace TvGameMode.Tv.WebOs;

public sealed record WebOsCommand(string Uri, JsonObject? Payload, FailureKind FailureKind, bool IsDoneWhenTvCloses = false);
