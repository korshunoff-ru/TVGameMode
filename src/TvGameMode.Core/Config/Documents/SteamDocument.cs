using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Config.Documents;

public sealed record SteamDocument
{
    public string? Path { get; init; }

    public bool StartIfClosed { get; init; } = Defaults.SteamStartIfClosed;

    public bool BigPicture { get; init; } = Defaults.SteamBigPicture;

    public bool CloseBigPictureOnPc { get; init; } = Defaults.SteamCloseBigPictureOnPc;
}
