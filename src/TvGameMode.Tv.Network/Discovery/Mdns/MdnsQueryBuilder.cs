using System.Buffers.Binary;
using System.Net;
using System.Text;

namespace TvGameMode.Tv.Network.Discovery.Mdns;

public static class MdnsQueryBuilder
{
    public const string MulticastAddress = "224.0.0.251";
    public const int MulticastPort = 5353;

    private const int HeaderLength = 12;
    private const int QuestionCountOffset = 4;
    private const ushort InternetClass = 1;
    private const char LabelSeparator = '.';

    public static DatagramProbe Create(IReadOnlyList<string> serviceNames)
    {
        using var stream = new MemoryStream();
        WriteHeader(stream, serviceNames.Count);
        foreach (var serviceName in serviceNames)
            WriteQuestion(stream, serviceName);

        return new DatagramProbe(new IPEndPoint(IPAddress.Parse(MulticastAddress), MulticastPort), stream.ToArray());
    }

    private static void WriteHeader(MemoryStream stream, int questionCount)
    {
        var header = new byte[HeaderLength];
        BinaryPrimitives.WriteUInt16BigEndian(header.AsSpan(QuestionCountOffset), (ushort)questionCount);
        stream.Write(header);
    }

    private static void WriteQuestion(MemoryStream stream, string serviceName)
    {
        foreach (var label in serviceName.Split(LabelSeparator))
        {
            var bytes = Encoding.UTF8.GetBytes(label);
            stream.WriteByte((byte)bytes.Length);
            stream.Write(bytes);
        }

        stream.WriteByte(0);
        WriteUInt16(stream, (ushort)DnsRecordType.Reference);
        WriteUInt16(stream, InternetClass);
    }

    private static void WriteUInt16(MemoryStream stream, ushort value)
    {
        Span<byte> buffer = stackalloc byte[sizeof(ushort)];
        BinaryPrimitives.WriteUInt16BigEndian(buffer, value);
        stream.Write(buffer);
    }
}
