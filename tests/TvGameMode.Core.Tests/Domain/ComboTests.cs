using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Tests.Domain;

public sealed class ComboTests
{
    [Theory]
    [InlineData(GamepadButtons.None, 0, false)]
    [InlineData(GamepadButtons.A, 1, false)]
    [InlineData(GamepadButtons.LB | GamepadButtons.RB, 2, true)]
    [InlineData(GamepadButtons.LB | GamepadButtons.RB | GamepadButtons.Start, 3, true)]
    public void Combo_is_assigned_from_two_buttons(GamepadButtons buttons, int count, bool isAssigned)
    {
        var combo = new Combo(buttons);

        combo.ButtonCount.ShouldBe(count);
        combo.IsAssigned.ShouldBe(isAssigned);
    }

    [Fact]
    public void Button_order_does_not_matter()
    {
        var first = new Combo(GamepadButtons.LB | GamepadButtons.Start);
        var second = new Combo(GamepadButtons.Start | GamepadButtons.LB);

        first.ShouldBe(second);
    }
}
