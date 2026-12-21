namespace TvGameMode.App.ViewModels.Common;

public sealed record DeviceOption(
    string Id,
    string Name,
    string? Description = null,
    DeviceIcon Icon = DeviceIcon.None,
    DeviceStatus Status = DeviceStatus.None,
    string? DisabledReason = null)
{
    public bool IsEnabled => DisabledReason is null;

    public string? DisplayDescription => DisabledReason ?? Description;
}
