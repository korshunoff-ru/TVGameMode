using TvGameMode.Core.Domain;

namespace TvGameMode.App.ViewModels.Dashboard;

public static class ComboFormatter
{
    private static readonly (GamepadButtons Button, string Name)[] ButtonNames =
    [
        (GamepadButtons.A, "A"),
        (GamepadButtons.B, "B"),
        (GamepadButtons.X, "X"),
        (GamepadButtons.Y, "Y"),
        (GamepadButtons.LB, "LB"),
        (GamepadButtons.RB, "RB"),
        (GamepadButtons.LT, "LT"),
        (GamepadButtons.RT, "RT"),
        (GamepadButtons.Back, "Back"),
        (GamepadButtons.Start, "Start"),
        (GamepadButtons.Guide, "Guide"),
        (GamepadButtons.LS, "LS"),
        (GamepadButtons.RS, "RS"),
        (GamepadButtons.DPadUp, "D↑"),
        (GamepadButtons.DPadDown, "D↓"),
        (GamepadButtons.DPadLeft, "D←"),
        (GamepadButtons.DPadRight, "D→"),
    ];

    public static IReadOnlyList<string> Names(Combo combo) =>
        [.. ButtonNames.Where(entry => combo.Buttons.HasFlag(entry.Button)).Select(entry => entry.Name)];

    public static IReadOnlyList<string> Slots(Combo combo)
    {
        var names = Names(combo);
        return [.. names, .. Enumerable.Repeat(string.Empty, Math.Max(0, Combo.MaxButtons - names.Count))];
    }

    public static string Text(Combo combo) => string.Join(" + ", Names(combo));
}
