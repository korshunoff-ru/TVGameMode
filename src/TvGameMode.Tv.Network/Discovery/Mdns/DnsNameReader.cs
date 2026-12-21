using System.Text;

namespace TvGameMode.Tv.Network.Discovery.Mdns;

public static class DnsNameReader
{
    private const int PointerFlag = 0xC0;
    private const int PointerOffsetMask = 0x3F;
    private const int ByteBits = 8;
    private const int MaxPointerJumps = 16;
    private const char LabelSeparator = '.';

    public static (string Name, int Next) Read(byte[] packet, int start)
    {
        var labels = new List<string>();
        var next = -1;
        var cursor = start;
        for (var jumps = 0; jumps <= MaxPointerJumps;)
        {
            var length = ByteAt(packet, cursor);
            if (length == 0)
                return (string.Join(LabelSeparator, labels), next < 0 ? cursor + 1 : next);

            if ((length & PointerFlag) == PointerFlag)
            {
                next = next < 0 ? cursor + 2 : next;
                cursor = ((length & PointerOffsetMask) << ByteBits) | ByteAt(packet, cursor + 1);
                jumps++;
                continue;
            }

            labels.Add(LabelAt(packet, cursor, length));
            cursor += 1 + length;
        }

        throw new FormatException("DNS name contains too many compression pointers");
    }

    private static int ByteAt(byte[] packet, int index) =>
        index >= 0 && index < packet.Length ? packet[index] : throw new FormatException("DNS packet is truncated");

    private static string LabelAt(byte[] packet, int cursor, int length) =>
        cursor + 1 + length <= packet.Length
            ? Encoding.UTF8.GetString(packet, cursor + 1, length)
            : throw new FormatException("DNS label exceeds the packet");
}
