using Shouldly;
using TvGameMode.App.Resources;
using TvGameMode.App.ViewModels.Toasts;
using TvGameMode.Core.Notifications;
using TvGameMode.Core.Results;
using TvGameMode.Core.Settings;

namespace TvGameMode.App.Tests.Toasts;

public sealed class SwitchFailedToastTests
{
    [Fact]
    public void Failed_switch_without_steam_link_says_to_install_it()
    {
        var toast = For(FailureKind.SteamLinkMissing);

        toast.Body.ShouldBe(Strings.ToastSteamLinkMissing);
    }

    [Fact]
    public void Other_failed_switch_says_the_mode_is_unchanged()
    {
        var toast = For(FailureKind.Unexpected);

        toast.Body.ShouldBe(Strings.ToastModeUnchanged);
    }

    private static ToastMessage For(FailureKind kind) =>
        NotificationToasts.For(new Notification(NotificationKind.Error, NotificationTopic.SwitchFailed, kind.ToString()), new AppSettings());
}
