namespace TvGameMode.Core.Tv;

public sealed record TvInputSnapshot(IReadOnlyList<int>? AvailableHdmi, int? ActiveHdmi)
{
    public static TvInputSnapshot Unknown { get; } = new(null, null);
}
