using System.Numerics;

namespace TvGameMode.Core.Domain;

public readonly record struct Combo(GamepadButtons Buttons)
{
    public const int MinButtons = 2;
    public const int MaxButtons = 4;

    public int ButtonCount => BitOperations.PopCount((uint)Buttons);

    public bool IsAssigned => ButtonCount >= MinButtons;
}
