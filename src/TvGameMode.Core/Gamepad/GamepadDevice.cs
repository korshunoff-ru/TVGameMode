namespace TvGameMode.Core.Gamepad;

public sealed record GamepadDevice(Guid Id, string Name, ushort VendorId, ushort ProductId)
{
    private const ushort SteamVendorId = 0x28DE;

    public bool IsSteamVirtual => VendorId == SteamVendorId;
}
