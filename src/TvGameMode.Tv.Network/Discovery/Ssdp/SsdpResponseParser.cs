using System.Text;

namespace TvGameMode.Tv.Network.Discovery.Ssdp;

public static class SsdpResponseParser
{
    private const string StatusLinePrefix = "HTTP/1.1 200";
    private const char HeaderSeparator = ':';

    private static readonly string[] LineBreaks = ["\r\n", "\n"];

    public static SsdpResponse? Parse(Datagram datagram)
    {
        var lines = Encoding.UTF8.GetString(datagram.Payload).Split(LineBreaks, StringSplitOptions.None);
        if (lines.Length == 0 || !lines[0].StartsWith(StatusLinePrefix, StringComparison.OrdinalIgnoreCase))
            return null;

        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var line in lines.Skip(1))
            AddHeader(headers, line);

        return new SsdpResponse(datagram.Source, headers);
    }

    private static void AddHeader(Dictionary<string, string> headers, string line)
    {
        var separatorIndex = line.IndexOf(HeaderSeparator, StringComparison.Ordinal);
        if (separatorIndex <= 0)
            return;

        headers[line[..separatorIndex].Trim()] = line[(separatorIndex + 1)..].Trim();
    }
}
