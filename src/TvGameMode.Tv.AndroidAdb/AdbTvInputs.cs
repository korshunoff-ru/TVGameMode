namespace TvGameMode.Tv.AndroidAdb;

public sealed record AdbTvInputs(IReadOnlyDictionary<int, string> HdmiInputIds, IReadOnlyList<string> SessionInputIds)
{
    public string? IdOfHdmi(int hdmiInput) => HdmiInputIds.TryGetValue(hdmiInput, out var id) ? id : null;

    public int? ActiveHdmi()
    {
        var activeId = SessionInputIds.LastOrDefault(id => HdmiInputIds.Values.Contains(id));
        return HdmiInputIds.Where(pair => pair.Value == activeId).Select(pair => (int?)pair.Key).FirstOrDefault();
    }
}
