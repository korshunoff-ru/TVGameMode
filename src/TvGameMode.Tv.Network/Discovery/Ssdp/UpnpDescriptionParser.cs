using System.Xml;
using System.Xml.Linq;

namespace TvGameMode.Tv.Network.Discovery.Ssdp;

public static class UpnpDescriptionParser
{
    private const string FriendlyNameElement = "friendlyName";
    private const string ManufacturerElement = "manufacturer";
    private const string ModelElement = "modelName";

    public static string? TvName(string xml)
    {
        try
        {
            var description = XDocument.Parse(xml);
            return TvNaming.Choose(
                ValueOf(description, FriendlyNameElement),
                ValueOf(description, ManufacturerElement),
                ValueOf(description, ModelElement));
        }
        catch (XmlException)
        {
            return null;
        }
    }

    private static string? ValueOf(XDocument description, string elementName) =>
        description.Descendants().FirstOrDefault(element => element.Name.LocalName == elementName)?.Value.Trim();
}
