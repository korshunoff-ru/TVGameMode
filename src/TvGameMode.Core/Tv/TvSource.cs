namespace TvGameMode.Core.Tv;

public sealed record TvSource(int? HdmiInput, string? AppId)
{
    public static TvSource Hdmi(int input) => new(input, null);

    public static TvSource App(string appId) => new(null, appId);
}
