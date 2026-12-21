using TvGameMode.Core.Tv;

namespace TvGameMode.App.ViewModels.SmartTv;

public sealed record TvCard(DiscoveredTv Tv, string Name, string Address, string StatusText, bool IsSelected)
{
    public bool IsOnline => Tv.IsOnline;
}
