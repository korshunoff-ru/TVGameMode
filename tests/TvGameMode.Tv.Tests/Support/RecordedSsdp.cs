namespace TvGameMode.Tv.Tests.Support;

public static class RecordedSsdp
{
    public const string AndroidTvLocation = "http://192.168.31.190:8008/ssdp/device-desc.xml";

    public const string ChromecastAndroidTvResponse =
        "HTTP/1.1 200 OK\r\nCACHE-CONTROL: max-age=1800\r\nEXT:\r\nLOCATION: http://192.168.31.190:8008/ssdp/device-desc.xml\r\n" +
        "SERVER: Linux/5.15.192-android14-11-gdfe1cac41300-dirty, UPnP/1.0, Chromecast/1.6.18\r\n" +
        "ST: upnp:rootdevice\r\n" +
        "USN: uuid:0e7a1b2c-3d4e-4f50-8a61-72b3c4d5e6f7::upnp:rootdevice\r\n\r\n";

    public const string RouterResponse =
        "HTTP/1.1 200 OK\r\nCACHE-CONTROL: max-age=1800\r\nLOCATION: http://192.168.1.1:5000/rootDesc.xml\r\n" +
        "SERVER: Linux/5.4 UPnP/1.1 MiniUPnPd/2.2\r\nST: urn:schemas-upnp-org:device:InternetGatewayDevice:1\r\n" +
        "USN: uuid:11111111-2222-3333-4444-555555555555::urn:schemas-upnp-org:device:InternetGatewayDevice:1\r\n\r\n";

    public const string AndroidTvDescription =
        "<?xml version=\"1.0\"?><root xmlns=\"urn:schemas-upnp-org:device-1-0\"><device>" +
        "<friendlyName>Living room TV</friendlyName></device></root>";
}
