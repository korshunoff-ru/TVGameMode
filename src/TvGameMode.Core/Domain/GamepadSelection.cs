namespace TvGameMode.Core.Domain;

public readonly record struct GamepadSelection(Guid? DeviceId)
{
    public static GamepadSelection Any => default;

    public bool IsAny => DeviceId is null;
}
