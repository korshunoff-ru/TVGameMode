namespace TvGameMode.Tv.Tests.WebOs;

public static class RecordedSsap
{
    public const string PromptShown = """{"type":"response","id":"register_0","payload":{"pairingType":"PROMPT","returnValue":true}}""";
    public const string Registered = """{"type":"registered","id":"register_0","payload":{"client-key":"c7f1a9e2b4d84e6f9a0b1c2d3e4f5a6b"}}""";
    public const string UserDenied = """{"type":"error","id":"register_0","error":"403 User denied access","payload":{}}""";
    public const string SwitchInputOk = """{"type":"response","id":"cmd_1","payload":{"returnValue":true}}""";
    public const string SwitchInputError = """{"type":"error","id":"cmd_1","error":"404 no such service or method","payload":{}}""";
    public const string UnrelatedNotification = """{"type":"response","id":"other_9","payload":{"returnValue":true}}""";
    public const string StoredKey = "c7f1a9e2b4d84e6f9a0b1c2d3e4f5a6b";
}
