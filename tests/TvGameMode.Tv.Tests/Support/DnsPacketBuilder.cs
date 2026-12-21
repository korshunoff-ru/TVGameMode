using System.Text;

namespace TvGameMode.Tv.Tests.Support;

public sealed class DnsPacketBuilder
{
    private const int HeaderLength = 12;
    private const int AnswerCountOffset = 6;
    private const int FlagsOffset = 2;
    private const ushort ResponseFlags = 0x8400;
    private const int PointerFlag = 0xC000;

    private readonly List<byte> _bytes = [.. new byte[HeaderLength]];
    private int _recordCount;

    public int Position => _bytes.Count;

    public int WriteName(string name)
    {
        var offset = Position;
        foreach (var label in name.Split('.'))
        {
            var bytes = Encoding.UTF8.GetBytes(label);
            _bytes.Add((byte)bytes.Length);
            _bytes.AddRange(bytes);
        }

        _bytes.Add(0);
        return offset;
    }

    public void WritePointer(int offset) => WriteUInt16(PointerFlag | offset);

    public void WriteUInt16(int value)
    {
        _bytes.Add((byte)(value >> 8));
        _bytes.Add((byte)(value & 0xFF));
    }

    public void WriteBytes(params byte[] bytes) => _bytes.AddRange(bytes);

    public void WriteText(string entry)
    {
        var bytes = Encoding.UTF8.GetBytes(entry);
        _bytes.Add((byte)bytes.Length);
        _bytes.AddRange(bytes);
    }

    public void WriteRecord(Action writeName, int type, Action writeData)
    {
        writeName();
        WriteUInt16(type);
        WriteUInt16(1);
        WriteBytes(0, 0, 0, 120);
        var lengthOffset = Position;
        WriteUInt16(0);
        var dataStart = Position;
        writeData();
        var length = Position - dataStart;
        _bytes[lengthOffset] = (byte)(length >> 8);
        _bytes[lengthOffset + 1] = (byte)(length & 0xFF);
        _recordCount++;
    }

    public byte[] Build()
    {
        var packet = _bytes.ToArray();
        packet[FlagsOffset] = ResponseFlags >> 8;
        packet[FlagsOffset + 1] = ResponseFlags & 0xFF;
        packet[AnswerCountOffset] = (byte)(_recordCount >> 8);
        packet[AnswerCountOffset + 1] = (byte)(_recordCount & 0xFF);
        return packet;
    }
}
