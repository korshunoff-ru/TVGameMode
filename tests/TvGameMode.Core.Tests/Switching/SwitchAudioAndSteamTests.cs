using TvGameMode.Core.Audio;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Results;
using TvGameMode.Core.Steam;
using TvGameMode.Core.Switching;
using TvGameMode.Core.Tests.Support;

namespace TvGameMode.Core.Tests.Switching;

public sealed class SwitchAudioAndSteamTests
{
    private readonly SwitchFixture _fixture = new();

    [Fact]
    public async Task Switching_to_tv_retries_audio_lookup_every_second_until_the_device_appears()
    {
        _fixture.Audio.LookupsBeforeEndpointsAppear = 2;
        var run = _fixture.RunAsync(Mode.Tv);

        await _fixture.Time.AdvanceWhenTimerCreatedAsync(4, TimeSpan.FromSeconds(1));
        await _fixture.Time.AdvanceWhenTimerCreatedAsync(5, TimeSpan.FromSeconds(1));
        var result = await run;

        result.Outcome.ShouldBe(SwitchOutcome.Success);
        _fixture.Audio.LookupCount.ShouldBe(3);
        _fixture.Audio.DefaultsSet.ShouldHaveSingleItem().Endpoint.Id.Value.ShouldBe("tv-audio");
    }

    [Fact]
    public async Task Missing_audio_device_after_three_attempts_is_a_warning_and_steam_still_starts()
    {
        _fixture.Audio.LookupsBeforeEndpointsAppear = int.MaxValue;
        var run = _fixture.RunAsync(Mode.Tv);

        await _fixture.Time.AdvanceWhenTimerCreatedAsync(4, TimeSpan.FromSeconds(1));
        await _fixture.Time.AdvanceWhenTimerCreatedAsync(5, TimeSpan.FromSeconds(1));
        var result = await run;

        result.Outcome.ShouldBe(SwitchOutcome.CompletedWithWarnings);
        result.Failures.ShouldContain(new StepFailure(FailureKind.AudioEndpointMissing, "tv-audio"));
        _fixture.Audio.LookupCount.ShouldBe(3);
        _fixture.Audio.VolumesSet.ShouldBeEmpty();
        _fixture.Steam.Launches.ShouldHaveSingleItem();
    }

    [Fact]
    public async Task Tv_sound_that_got_a_new_identifier_is_found_by_its_name()
    {
        var renewed = new AudioEndpoint(SettingsFactory.Audio("renewed").Id, "tv-audio", IsActive: true);
        _fixture.Audio.Endpoints = [renewed];

        var result = await _fixture.RunAsync(Mode.Tv);

        result.Outcome.ShouldBe(SwitchOutcome.Success);
        _fixture.Audio.DefaultsSet.ShouldHaveSingleItem().Endpoint.ShouldBe(renewed);
    }

    [Fact]
    public async Task Failed_audio_change_is_a_warning_and_later_steps_still_run()
    {
        _fixture.Audio.SetDefaultResult = StepResult.Failed(new StepFailure(FailureKind.AudioChangeFailed));

        var result = await _fixture.RunAsync(Mode.Tv);

        result.Outcome.ShouldBe(SwitchOutcome.CompletedWithWarnings);
        _fixture.Steam.Launches.ShouldHaveSingleItem();
    }

    [Fact]
    public async Task Volume_is_left_alone_when_the_profile_does_not_change_it()
    {
        _fixture.Settings = _fixture.Settings with
        {
            TvProfile = _fixture.Settings.TvProfile with { Volume = new VolumeSetting.Unchanged() },
        };

        await _fixture.RunAsync(Mode.Tv);

        _fixture.Audio.VolumesSet.ShouldBeEmpty();
    }

    [Fact]
    public async Task Communications_role_is_included_only_when_enabled()
    {
        _fixture.Settings = _fixture.Settings with { Audio = new Core.Settings.AudioSettings { AlsoSetCommunications = true } };

        await _fixture.RunAsync(Mode.Tv);

        _fixture.Audio.DefaultsSet.ShouldHaveSingleItem().Roles
            .ShouldBe(AudioRoles.Console | AudioRoles.Multimedia | AudioRoles.Communications);
    }

    [Fact]
    public async Task Console_and_multimedia_roles_are_always_changed()
    {
        await _fixture.RunAsync(Mode.Tv);

        _fixture.Audio.DefaultsSet.ShouldHaveSingleItem().Roles.ShouldBe(AudioRoles.Console | AudioRoles.Multimedia);
    }

    [Fact]
    public async Task Steam_is_launched_in_big_picture_with_the_configured_path()
    {
        _fixture.Settings = _fixture.Settings with { Steam = _fixture.Settings.Steam with { Path = @"C:\Steam\steam.exe" } };

        await _fixture.RunAsync(Mode.Tv);

        _fixture.Steam.Launches.ShouldBe([new SteamLaunchRequest(@"C:\Steam\steam.exe", true)]);
    }

    [Fact]
    public async Task Steam_is_not_launched_when_it_is_closed_and_autostart_is_off()
    {
        _fixture.Settings = _fixture.Settings with { Steam = _fixture.Settings.Steam with { StartIfClosed = false } };

        var result = await _fixture.RunAsync(Mode.Tv);

        result.Outcome.ShouldBe(SwitchOutcome.Success);
        _fixture.Steam.Launches.ShouldBeEmpty();
    }

    [Fact]
    public async Task Running_steam_is_switched_to_big_picture()
    {
        _fixture.Steam.State = SteamState.Running;

        await _fixture.RunAsync(Mode.Tv);

        _fixture.Steam.OpenBigPictureCount.ShouldBe(1);
        _fixture.Steam.Launches.ShouldBeEmpty();
    }

    [Fact]
    public async Task Running_steam_stays_as_it_is_when_big_picture_is_off()
    {
        _fixture.Settings = _fixture.Settings with { Steam = _fixture.Settings.Steam with { BigPicture = false } };
        _fixture.Steam.State = SteamState.Running;

        await _fixture.RunAsync(Mode.Tv);

        _fixture.Steam.OpenBigPictureCount.ShouldBe(0);
    }

    [Fact]
    public async Task Missing_steam_executable_is_a_warning()
    {
        _fixture.Steam.LaunchResult = StepResult.Failed(new StepFailure(FailureKind.SteamNotFound));

        var result = await _fixture.RunAsync(Mode.Tv);

        result.Outcome.ShouldBe(SwitchOutcome.CompletedWithWarnings);
        result.Failures.ShouldContain(failure => failure.Kind == FailureKind.SteamNotFound);
    }

    [Fact]
    public async Task Unexpected_exception_in_a_step_becomes_a_warning_instead_of_crashing()
    {
        _fixture.Steam.ExceptionOnGetState = new InvalidOperationException("boom");

        var result = await _fixture.RunAsync(Mode.Tv);

        result.Outcome.ShouldBe(SwitchOutcome.CompletedWithWarnings);
        result.Failures.ShouldContain(new StepFailure(FailureKind.Unexpected, nameof(SwitchStepId.StartSteam)));
    }
}
