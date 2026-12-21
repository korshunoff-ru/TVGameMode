namespace TvGameMode.Tv.Tests.Support;

public static class MdnsPackets
{
    private const int PointerType = 12;
    private const int TextType = 16;
    private const int ServiceType = 33;
    private const int AddressType = 1;

    public static byte[] Announcement(string serviceName, string instanceName, byte[] address, params string[] textEntries)
    {
        var builder = new DnsPacketBuilder();
        var instanceOffset = 0;
        builder.WriteRecord(
            () => builder.WriteName(serviceName),
            PointerType,
            () => instanceOffset = builder.WriteName($"{instanceName}.{serviceName}"));
        var hostOffset = 0;
        builder.WriteRecord(
            () => builder.WritePointer(instanceOffset),
            ServiceType,
            () =>
            {
                builder.WriteBytes(0, 0, 0, 0, 0x1F, 0x49);
                hostOffset = builder.WriteName("tv-host.local");
            });
        builder.WriteRecord(
            () => builder.WritePointer(instanceOffset),
            TextType,
            () => Array.ForEach(textEntries, builder.WriteText));
        builder.WriteRecord(() => builder.WritePointer(hostOffset), AddressType, () => builder.WriteBytes(address));
        return builder.Build();
    }

    public static byte[] AndroidTv(string instanceName, byte[] address) =>
        Announcement("_androidtvremote2._tcp.local", instanceName, address, "bt=AA:BB:CC:DD:EE:FF");

    public static byte[] Chromecast(string instanceName, byte[] address) =>
        Announcement("_googlecast._tcp.local", instanceName, address, "id=4c5d6e7f8091a2b3c4d5e6f708192a3b", "fn=Living Room TV", "md=Chromecast");
}
