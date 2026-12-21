using TvGameMode.App.Resources;
using TvGameMode.App.Tests.Support;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Gamepad;

namespace TvGameMode.App.Tests.Shell;

public sealed class GamepadIndicatorViewModelTests : IDisposable
{
    private readonly ShellFixture _fixture = new();
    private readonly GamepadDevice _xbox = Device("Xbox Wireless Controller");
    private readonly GamepadDevice _dualSense = Device("DualSense Wireless");

    public void Dispose() => _fixture.Dispose();

    [Fact]
    public void Without_controllers_the_indicator_is_disconnected()
    {
        _fixture.Indicator.IsConnected.ShouldBeFalse();
        _fixture.Indicator.Name.ShouldBe(Strings.GamepadNotConnected);
    }

    [Fact]
    public void Connected_controller_is_shown_by_name()
    {
        _fixture.Gamepad.Connect(_xbox);

        _fixture.Indicator.IsConnected.ShouldBeTrue();
        _fixture.Indicator.Name.ShouldBe(_xbox.Name);
    }

    [Fact]
    public void With_several_controllers_and_any_selected_the_last_active_one_is_shown_with_a_counter()
    {
        _fixture.Gamepad.Connect(_xbox);
        _fixture.Gamepad.Connect(_dualSense);

        _fixture.Gamepad.Press(_dualSense, GamepadButtons.A);

        _fixture.Indicator.Name.ShouldBe($"{_dualSense.Name} +1");
    }

    [Fact]
    public void Disconnecting_the_last_controller_turns_the_indicator_red()
    {
        _fixture.Gamepad.Connect(_xbox);

        _fixture.Gamepad.Disconnect(_xbox);

        _fixture.Indicator.IsConnected.ShouldBeFalse();
        _fixture.Indicator.Name.ShouldBe(Strings.GamepadNotConnected);
    }

    [Fact]
    public void Selected_controller_is_shown_without_a_counter_and_other_controllers_are_ignored()
    {
        _fixture.Coordinator.Store.Current = _fixture.Coordinator.Store.Current with
        {
            App = _fixture.Coordinator.Store.Current.App with { Gamepad = new GamepadSelection(_dualSense.Id) },
        };
        _fixture.Gamepad.Connect(_xbox);
        _fixture.Indicator.IsConnected.ShouldBeFalse();

        _fixture.Gamepad.Connect(_dualSense);

        _fixture.Indicator.Name.ShouldBe(_dualSense.Name);
    }

    private static GamepadDevice Device(string name) => new(Guid.NewGuid(), name, 0x045E, 0x0B13);
}
