using TvGameMode.App.Views;

namespace TvGameMode.App.Infrastructure;

public sealed class WpfTrayNotice : ITrayNotice
{
    public void Show() => new TrayNoticeWindow().Show();
}
