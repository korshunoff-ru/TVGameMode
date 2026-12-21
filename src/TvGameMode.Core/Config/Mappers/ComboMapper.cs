using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Config.Mappers;

internal static class ComboMapper
{
    public static Combo Read(string[]? names)
    {
        var buttons = GamepadButtons.None;
        foreach (var name in names ?? [])
            buttons |= ParseButton(name);

        return new Combo(buttons);
    }

    public static string[] Write(Combo combo) =>
        [.. Enum.GetValues<GamepadButtons>().Where(button => button != GamepadButtons.None && combo.Buttons.HasFlag(button)).Select(button => button.ToString())];

    private static GamepadButtons ParseButton(string? name) =>
        Enum.TryParse<GamepadButtons>(name, ignoreCase: true, out var button) && Enum.IsDefined(button)
            ? button
            : GamepadButtons.None;
}
