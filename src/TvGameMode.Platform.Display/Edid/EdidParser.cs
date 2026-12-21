using TvGameMode.Core.Display;

namespace TvGameMode.Platform.Display.Edid;

internal static class EdidParser
{
    private const int FirstDescriptorOffset = 54;
    private const int BaseDescriptorCount = 4;

    public static IReadOnlyList<VideoMode> Parse(byte[] edid)
    {
        if (edid.Length < EdidBlocks.Size || !EdidBlocks.IsValidBase(edid.AsSpan(0, EdidBlocks.Size)))
            return [];

        var modes = new HashSet<VideoMode>(ReadBaseDescriptors(edid));
        foreach (var block in Extensions(edid))
            modes.UnionWith(CtaExtension.Read(block));

        return [.. modes];
    }

    private static List<VideoMode> ReadBaseDescriptors(byte[] edid)
    {
        var modes = new List<VideoMode>();
        for (var slot = 0; slot < BaseDescriptorCount; slot++)
        {
            var offset = FirstDescriptorOffset + (slot * EdidBlocks.DescriptorSize);
            if (DetailedTiming.TryRead(edid.AsSpan(offset, EdidBlocks.DescriptorSize), out var mode))
                modes.Add(mode);
        }

        return modes;
    }

    private static IEnumerable<byte[]> Extensions(byte[] edid)
    {
        var count = Math.Min(EdidBlocks.ExtensionCount(edid), edid.Length / EdidBlocks.Size - 1);
        for (var index = 1; index <= count; index++)
            yield return edid.AsSpan(index * EdidBlocks.Size, EdidBlocks.Size).ToArray();
    }
}
