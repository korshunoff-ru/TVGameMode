namespace TvGameMode.Core.Domain;

[Flags]
public enum GamepadButtons
{
    None = 0,
    A = 1 << 0,
    B = 1 << 1,
    X = 1 << 2,
    Y = 1 << 3,
    LB = 1 << 4,
    RB = 1 << 5,
    LT = 1 << 6,
    RT = 1 << 7,
    Back = 1 << 8,
    Start = 1 << 9,
    Guide = 1 << 10,
    LS = 1 << 11,
    RS = 1 << 12,
    DPadUp = 1 << 13,
    DPadDown = 1 << 14,
    DPadLeft = 1 << 15,
    DPadRight = 1 << 16,
}
