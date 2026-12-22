using Shouldly;
using TvGameMode.App.Resources;
using TvGameMode.App.ViewModels.Toasts;
using TvGameMode.Core.Notifications;
using TvGameMode.Core.Results;

namespace TvGameMode.App.Tests.Toasts;

public sealed class SwitchFailedToastTests
{
    [Fact]
    public void Failed_switch_without_steam_link_says_to_install_it()
    {
        var toast = For(FailureKind.SteamLinkMissing);

        toast.ShouldNotBeNull().Body.ShouldBe(Strings.ToastSteamLinkMissing);
    }

    [Theory]
    [InlineData(NotificationTopic.SwitchFailed)]
    [InlineData(NotificationTopic.SwitchedToTv)]
    [InlineData(NotificationTopic.SwitchedToPc)]
    public void Results_shown_on_the_main_screen_are_not_repeated_in_a_toast(NotificationTopic topic)
    {
        var toast = NotificationToasts.For(new Notification(NotificationKind.Error, topic, nameof(FailureKind.Unexpected)));

        toast.ShouldBeNull();
    }

    private static ToastMessage? For(FailureKind kind) =>
        NotificationToasts.For(new Notification(NotificationKind.Error, NotificationTopic.SwitchFailed, kind.ToString()));
}
