using Microsoft.Extensions.Time.Testing;
using TvGameMode.App.Tests.Support;
using TvGameMode.App.ViewModels.Toasts;

namespace TvGameMode.App.Tests.Toasts;

public sealed class ToastCenterTests : IDisposable
{
    private readonly FakeTimeProvider _time = new();
    private readonly ToastCenter _center;

    public ToastCenterTests() => _center = new ToastCenter(_time, new ImmediateUiContext());

    public void Dispose() => _center.Dispose();

    [Theory]
    [InlineData(ToastKind.Info)]
    [InlineData(ToastKind.Success)]
    public void Info_and_success_toasts_disappear_after_three_and_a_half_seconds(ToastKind kind)
    {
        _center.Show(new ToastMessage(kind, "Title"));

        _time.Advance(TimeSpan.FromSeconds(3));
        _center.Toasts.Count.ShouldBe(1);

        _time.Advance(TimeSpan.FromSeconds(0.3));
        _center.Toasts.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(ToastKind.Warning)]
    [InlineData(ToastKind.Error)]
    public void Warning_and_error_toasts_stay_for_six_seconds(ToastKind kind)
    {
        _center.Show(new ToastMessage(kind, "Title"));

        _time.Advance(TimeSpan.FromSeconds(5.9));
        _center.Toasts.Count.ShouldBe(1);

        _time.Advance(TimeSpan.FromSeconds(0.2));
        _center.Toasts.ShouldBeEmpty();
    }

    [Fact]
    public void Identical_messages_are_shown_as_separate_toasts()
    {
        var message = new ToastMessage(ToastKind.Info, "Same");

        _center.Show(message);
        _center.Show(message);

        _center.Toasts.Count.ShouldBe(2);
    }
}
