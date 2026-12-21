using System.Xml;
using System.Xml.Linq;

namespace TvGameMode.Tv.Network.Discovery.Ssdp;

public static class UpnpDescriptionParser
{
    private const string FriendlyNameElement = "friendlyName";

    public static string? FriendlyName(string xml)
    {
        try
        {
            return XDocument.Parse(xml).Descendants()
                .FirstOrDefault(element => element.Name.LocalName == FriendlyNameElement)?.Value.Trim();
        }
        catch (XmlException)
        {
            return null;
        }
    }
}
