using TvGameMode.Core.Display;
using TvGameMode.Core.Domain;
using TvGameMode.Platform.Display.Edid;

namespace TvGameMode.Platform.Display.Tests.Edid;

public sealed class EdidParserTests
{
    private const byte Vic1080p60 = 16;
    private const byte Vic1080p60Native = 16 + 128;
    private const byte Vic1080i60 = 5;
    private const byte Vic2160p30 = 95;
    private const byte Vic2160p60 = 97;
    private const byte Vic2160p100 = 117;
    private const byte Vic2160p120 = 118;
    private const byte UnknownVic = 250;

    [Fact]
    public void Monitor_without_cta_block_reports_its_detailed_timings()
    {
        var edid = new EdidBuilder()
            .WithBaseTiming(0, TimingSpec.QuadHd144)
            .WithBaseTiming(1, TimingSpec.FullHd60)
            .Build();

        EdidParser.Parse(edid).ShouldBe([Mode(2560, 1440, 144), Mode(1920, 1080, 60)], ignoreOrder: true);
    }

    [Fact]
    public void Descriptor_slots_with_zero_pixel_clock_are_not_timings()
    {
        var edid = new EdidBuilder()
            .WithBaseTiming(0, TimingSpec.FullHd60)
            .WithBaseText(1)
            .Build();

        EdidParser.Parse(edid).ShouldBe([Mode(1920, 1080, 60)]);
    }

    [Fact]
    public void Tv_video_data_blocks_report_every_progressive_vic()
    {
        var edid = new EdidBuilder()
            .WithBaseTiming(0, TimingSpec.Uhd60)
            .WithVideoBlock(Vic1080p60, Vic2160p30, Vic2160p60, Vic2160p100, Vic2160p120)
            .Build();

        EdidParser.Parse(edid).ShouldBe(
            [Mode(1920, 1080, 60), Mode(3840, 2160, 30), Mode(3840, 2160, 60), Mode(3840, 2160, 100), Mode(3840, 2160, 120)],
            ignoreOrder: true);
    }

    [Fact]
    public void Native_flag_on_a_low_vic_is_ignored_when_reading_the_mode()
    {
        var edid = new EdidBuilder().WithBaseTiming(0, TimingSpec.QuadHd144).WithVideoBlock(Vic1080p60Native).Build();

        EdidParser.Parse(edid).ShouldContain(Mode(1920, 1080, 60));
    }

    [Fact]
    public void Modes_listed_only_for_ycbcr_420_are_included()
    {
        var edid = new EdidBuilder()
            .WithBaseTiming(0, TimingSpec.FullHd60)
            .WithYCbCr420Block(Vic2160p120)
            .Build();

        EdidParser.Parse(edid).ShouldContain(Mode(3840, 2160, 120));
    }

    [Fact]
    public void Interlaced_and_unknown_vics_are_skipped()
    {
        var edid = new EdidBuilder().WithBaseTiming(0, TimingSpec.FullHd60).WithVideoBlock(Vic1080i60, UnknownVic).Build();

        EdidParser.Parse(edid).ShouldBe([Mode(1920, 1080, 60)]);
    }

    [Fact]
    public void Interlaced_detailed_timing_is_skipped()
    {
        var interlaced = TimingSpec.FullHd60 with { IsInterlaced = true };
        var edid = new EdidBuilder().WithBaseTiming(0, interlaced).WithBaseTiming(1, TimingSpec.QuadHd144).Build();

        EdidParser.Parse(edid).ShouldBe([Mode(2560, 1440, 144)]);
    }

    [Fact]
    public void Detailed_timings_after_the_cta_data_blocks_are_read()
    {
        var edid = new EdidBuilder()
            .WithBaseTiming(0, TimingSpec.FullHd60)
            .WithVideoBlock(Vic1080p60)
            .WithCtaTiming(TimingSpec.Uhd60)
            .Build();

        EdidParser.Parse(edid).ShouldContain(Mode(3840, 2160, 60));
    }

    [Fact]
    public void Corrupted_base_checksum_means_no_modes()
    {
        var edid = new EdidBuilder().WithBaseTiming(0, TimingSpec.FullHd60).WithVideoBlock(Vic2160p60).Build(corruptBaseChecksum: true);

        EdidParser.Parse(edid).ShouldBeEmpty();
    }

    [Fact]
    public void Corrupted_extension_checksum_drops_only_the_extension()
    {
        var edid = new EdidBuilder().WithBaseTiming(0, TimingSpec.FullHd60).WithVideoBlock(Vic2160p60).Build(corruptCtaChecksum: true);

        EdidParser.Parse(edid).ShouldBe([Mode(1920, 1080, 60)]);
    }

    [Fact]
    public void Wrong_header_means_no_modes()
    {
        var edid = new EdidBuilder().WithBaseTiming(0, TimingSpec.FullHd60).Build();
        edid[1] = 0x00;

        EdidParser.Parse(edid).ShouldBeEmpty();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(64)]
    [InlineData(127)]
    public void Truncated_data_means_no_modes(int length) => EdidParser.Parse(new byte[length]).ShouldBeEmpty();

    private static VideoMode Mode(int width, int height, int hertz) =>
        DisplayResolution.TryCreate(width, height, out var resolution)
            ? new VideoMode(resolution, hertz)
            : throw new ArgumentOutOfRangeException(nameof(width));
}
