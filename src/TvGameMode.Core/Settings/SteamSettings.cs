namespace TvGameMode.Core.Settings;

public sealed record SteamSettings
{
    public string? Path { get; init; }

    public bool StartIfClosed { get; init; } = Defaults.SteamStartIfClosed;

    public bool BigPicture { get; init; } = Defaults.SteamBigPicture;

    public bool CloseBigPictureOnPc { get; init; } = Defaults.SteamCloseBigPictureOnPc;
}
