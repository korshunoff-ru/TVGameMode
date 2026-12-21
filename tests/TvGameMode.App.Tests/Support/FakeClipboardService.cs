using TvGameMode.App.Infrastructure;

namespace TvGameMode.App.Tests.Support;

public sealed class FakeClipboardService : IClipboardService
{
    public string? Text { get; private set; }

    public void SetText(string text) => Text = text;
}
