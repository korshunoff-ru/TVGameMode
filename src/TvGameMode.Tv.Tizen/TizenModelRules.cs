namespace TvGameMode.Tv.Tizen;

public sealed class TizenModelRules(IReadOnlyCollection<string> cycleOnlyModelPrefixes)
{
    public static TizenModelRules Default { get; } = new([]);

    public bool IsCycleOnly(string modelName) =>
        cycleOnlyModelPrefixes.Any(prefix => modelName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
}
