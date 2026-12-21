using TvGameMode.Core.Domain;

namespace TvGameMode.Tv.Network.Wol;

public static class WakeOnLanPacket
{
    public const int Length = 102;

    private const int SyncByteCount = 6;
    private const int MacRepeatCount = 16;
    private const byte SyncByte = 0xFF;
    private const string MacSeparator = ":";

    public static byte[] Create(MacAddress mac)
    {
        var macBytes = Convert.FromHexString(mac.Value.Replace(MacSeparator, string.Empty, StringComparison.Ordinal));
        var packet = new byte[Length];
        packet.AsSpan(0, SyncByteCount).Fill(SyncByte);
        for (var repeat = 0; repeat < MacRepeatCount; repeat++)
            macBytes.CopyTo(packet, SyncByteCount + (repeat * macBytes.Length));

        return packet;
    }
}
