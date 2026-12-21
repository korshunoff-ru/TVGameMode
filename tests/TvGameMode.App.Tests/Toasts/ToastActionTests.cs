using TvGameMode.App.Resources;
using TvGameMode.App.Tests.Support;
using TvGameMode.App.ViewModels.Settings;
using TvGameMode.App.ViewModels.Shell;
using TvGameMode.App.ViewModels.Toasts;
using TvGameMode.Core.Notifications;

namespace TvGameMode.App.Tests.Toasts;

public sealed class ToastActionTests : IDisposable
{
    private readonly ShellFixture _fixture = new();

    public void Dispose() => _fixture.Dispose();

    private NotificationToastActions CreateActions() => new(new Lazy<MainWindowViewModel>(_fixture.Window));

    [Fact]
    public void Toast_without_an_action_has_no_button()
    {
        var item = new ToastItem(new ToastMessage(ToastKind.Info, "Title"));

        item.HasAction.ShouldBeFalse();
        item.ActionCommand.CanExecute(null).ShouldBeFalse();
    }

    [Fact]
    public void Toast_action_runs_when_its_command_executes()
    {
        var calls = 0;
        var item = new ToastItem(new ToastMessage(ToastKind.Error, "Title", "Body", new ToastAction("Open", () => calls++)));

        item.HasAction.ShouldBeTrue();
        item.ActionLabel.ShouldBe("Open");
        item.ActionCommand.Execute(null);

        calls.ShouldBe(1);
    }

    [Fact]
    public void Missing_steam_toast_offers_to_open_the_general_settings()
    {
        var action = CreateActions().For(NotificationTopic.SteamNotFound);

        action.ShouldNotBeNull().Label.ShouldBe(Strings.ToastOpenSettings);
    }

    [Fact]
    public void Open_settings_action_restores_the_window_and_selects_the_general_tab()
    {
        var restored = 0;
        _fixture.Window.WindowActionRequested += (_, action) => restored += action == WindowAction.Restore ? 1 : 0;
        var action = CreateActions().For(NotificationTopic.SteamNotFound);

        action!.Invoke();

        restored.ShouldBe(1);
        _fixture.Pages.IsSettingsOpen.ShouldBeTrue();
        _fixture.Settings.SelectedPage.ShouldBe(SettingsPage.General);
    }

    [Theory]
    [InlineData(NotificationTopic.SwitchedToTv)]
    [InlineData(NotificationTopic.SwitchFailed)]
    [InlineData(NotificationTopic.TvDidNotRespond)]
    public void Other_notifications_have_no_action(NotificationTopic topic)
    {
        CreateActions().For(topic).ShouldBeNull();
    }
}
