using System.Buffers.Binary;
using System.Net;
using System.Text;

namespace TvGameMode.Tv.Network.Discovery.Mdns;

public sealed class DnsPacketReader
{
    private const int HeaderLength = 12;
    private const int QuestionTailLength = 4;
    private const int RecordFixedLength = 10;
    private const int RecordDataLengthOffset = 8;
    private const int ServiceFixedLength = 6;
    private const int Ipv4Length = 4;
    private const int QuestionCountOffset = 4;
    private const int AnswerCountOffset = 6;
    private const int AuthorityCountOffset = 8;
    private const int AdditionalCountOffset = 10;
    private const char TextSeparator = '=';

    private readonly byte[] _packet;
    private int _position;

    private DnsPacketReader(byte[] packet) => _packet = packet;

    public static bool TryRead(byte[] packet, out IReadOnlyList<DnsRecord> records)
    {
        try
        {
            records = new DnsPacketReader(packet).ReadAll();
            return true;
        }
        catch (Exception exception) when (exception is FormatException or ArgumentException)
        {
            records = [];
            return false;
        }
    }

    private List<DnsRecord> ReadAll()
    {
        RequireUpTo(HeaderLength);
        var questionCount = ReadUInt16(QuestionCountOffset);
        var recordCount = ReadUInt16(AnswerCountOffset) + ReadUInt16(AuthorityCountOffset) + ReadUInt16(AdditionalCountOffset);
        _position = HeaderLength;
        for (var question = 0; question < questionCount; question++)
            _position = DnsNameReader.Read(_packet, _position).Next + QuestionTailLength;

        var records = new List<DnsRecord>();
        for (var record = 0; record < recordCount; record++)
            records.Add(ReadRecord());

        return records;
    }

    private DnsRecord ReadRecord()
    {
        var (name, next) = DnsNameReader.Read(_packet, _position);
        _position = next;
        var rawType = ReadUInt16(_position);
        var type = Enum.IsDefined((DnsRecordType)rawType) ? (DnsRecordType)rawType : DnsRecordType.Other;
        var dataLength = ReadUInt16(_position + RecordDataLengthOffset);
        _position += RecordFixedLength;
        RequireUpTo(_position + dataLength);
        var data = ReadData(type, dataLength);
        _position += dataLength;
        return new DnsRecord(name, type, data);
    }

    private DnsRecordData ReadData(DnsRecordType type, int length) =>
        type switch
        {
            DnsRecordType.Reference => new DnsRecordData { Target = DnsNameReader.Read(_packet, _position).Name },
            DnsRecordType.Service => new DnsRecordData { Target = DnsNameReader.Read(_packet, _position + ServiceFixedLength).Name },
            DnsRecordType.Address when length == Ipv4Length => new DnsRecordData { Address = new IPAddress(_packet.AsSpan(_position, Ipv4Length)) },
            DnsRecordType.Text => new DnsRecordData { Text = ReadText(length) },
            _ => DnsRecordData.Empty,
        };

    private Dictionary<string, string> ReadText(int length)
    {
        var text = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var end = _position + length;
        for (var cursor = _position; cursor < end;)
        {
            var entryLength = _packet[cursor];
            RequireUpTo(cursor + 1 + entryLength);
            AddTextEntry(text, Encoding.UTF8.GetString(_packet, cursor + 1, entryLength));
            cursor += 1 + entryLength;
        }

        return text;
    }

    private static void AddTextEntry(Dictionary<string, string> text, string entry)
    {
        var separatorIndex = entry.IndexOf(TextSeparator, StringComparison.Ordinal);
        if (separatorIndex > 0)
            text[entry[..separatorIndex]] = entry[(separatorIndex + 1)..];
    }

    private int ReadUInt16(int offset)
    {
        RequireUpTo(offset + sizeof(ushort));
        return BinaryPrimitives.ReadUInt16BigEndian(_packet.AsSpan(offset));
    }

    private void RequireUpTo(int end)
    {
        if (end > _packet.Length)
            throw new FormatException("DNS packet is truncated");
    }
}
