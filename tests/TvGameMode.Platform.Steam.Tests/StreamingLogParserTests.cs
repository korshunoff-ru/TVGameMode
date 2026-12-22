using Shouldly;

namespace TvGameMode.Platform.Steam.Tests;

public sealed class StreamingLogParserTests
{
    private const string Started = "[2026-12-22 19:30:16][22512.51] Streaming started to Mi TV at 192.168.1.50:58474";
    private const string Switched = "[2026-12-22 19:30:20][22516.10] >>> Stopped desktop stream";
    private const string Ended = "[2026-12-22 19:30:41][22537.79] Restoring default audio device: Speakers";

    [Fact]
    public void Stream_is_running_after_it_has_started()
    {
        var snapshot = StreamingLogParser.Parse([Started, Switched]);

        snapshot.IsStreaming.ShouldBeTrue();
        snapshot.SessionId.ShouldBe("[2026-12-22 19:30:16][22512.51");
    }

    [Fact]
    public void Stream_has_ended_once_the_audio_device_is_restored()
    {
        var snapshot = StreamingLogParser.Parse([Started, Switched, Ended]);

        snapshot.IsStreaming.ShouldBeFalse();
    }
}
