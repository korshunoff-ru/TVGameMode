namespace TvGameMode.Tv.Tests.Support;

public static class RecordedSsdp
{
    public const string LgLocation = "http://192.168.1.50:1/";
    public const string SamsungLocation = "http://192.168.1.60:9197/dmr";

    public const string LgResponse =
        "HTTP/1.1 200 OK\r\nCACHE-CONTROL: max-age=3600\r\nEXT:\r\nLOCATION: http://192.168.1.50:1/\r\n" +
        "SERVER: Linux/4.4.84-169.lgsmartfw UPnP/1.0 WebOS/05.30.35 UPnP-Device-Host/1.0\r\n" +
        "ST: urn:lge-com:service:webos-second-screen:1\r\n" +
        "USN: uuid:a9c3c1c2-0f4b-4a2e-8a56-1d2c3e4f5a6b::urn:lge-com:service:webos-second-screen:1\r\n\r\n";

    public const string SamsungResponse =
        "HTTP/1.1 200 OK\r\nCACHE-CONTROL: max-age=1800\r\nEXT:\r\nLOCATION: http://192.168.1.60:9197/dmr\r\n" +
        "SERVER: SHP, UPnP/1.0, Samsung UPnP SDK/1.0\r\n" +
        "ST: urn:samsung.com:device:RemoteControlReceiver:1\r\n" +
        "USN: uuid:0b8f2c7e-5d3a-4c1b-9f10-77aa55cc33dd::urn:samsung.com:device:RemoteControlReceiver:1\r\n\r\n";

    public const string ChromecastAndroidTvResponse =
        "HTTP/1.1 200 OK\r\nCACHE-CONTROL: max-age=1800\r\nEXT:\r\nLOCATION: http://192.168.31.190:8008/ssdp/device-desc.xml\r\n" +
        "SERVER: Linux/5.15.192-android14-11-gdfe1cac41300-dirty, UPnP/1.0, Chromecast/1.6.18\r\n" +
        "ST: upnp:rootdevice\r\n" +
        "USN: uuid:0e7a1b2c-3d4e-4f50-8a61-72b3c4d5e6f7::upnp:rootdevice\r\n\r\n";

    public const string RouterResponse =
        "HTTP/1.1 200 OK\r\nCACHE-CONTROL: max-age=1800\r\nLOCATION: http://192.168.1.1:5000/rootDesc.xml\r\n" +
        "SERVER: Linux/5.4 UPnP/1.1 MiniUPnPd/2.2\r\nST: urn:schemas-upnp-org:device:InternetGatewayDevice:1\r\n" +
        "USN: uuid:11111111-2222-3333-4444-555555555555::urn:schemas-upnp-org:device:InternetGatewayDevice:1\r\n\r\n";

    public const string LgDescription =
        "<?xml version=\"1.0\"?><root xmlns=\"urn:schemas-upnp-org:device-1-0\"><device>" +
        "<friendlyName>[LG] webOS TV OLED55C1</friendlyName><manufacturer>LG Electronics</manufacturer></device></root>";

    public const string SamsungDescription =
        "<?xml version=\"1.0\"?><root xmlns=\"urn:schemas-upnp-org:device-1-0\"><device>" +
        "<friendlyName>[TV] Samsung Q60 Series (55)</friendlyName></device></root>";
}
