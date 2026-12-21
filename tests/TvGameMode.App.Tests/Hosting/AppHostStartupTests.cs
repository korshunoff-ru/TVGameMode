using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TvGameMode.App.Composition;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Logging;

namespace TvGameMode.App.Tests.Hosting;

public sealed class AppHostStartupTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "TvGameModeTests", Guid.NewGuid().ToString("N"));

    public void Dispose() => Directory.Delete(_directory, recursive: true);

    [Fact]
    public async Task Starting_the_host_writes_the_start_line_to_the_buffer_and_the_file()
    {
        string buffered;
        using (var host = CreateHost())
        {
            await host.StartAsync();
            buffered = host.Services.GetRequiredService<LogBuffer>().Snapshot().Single(entry => entry.Message.Contains("TV Game Mode started")).Message;
            await host.StopAsync();
        }

        buffered.ShouldContain("started");
        ReadLogFiles().ShouldContain("started");
    }

    [Fact]
    public async Task Start_line_is_written_even_when_there_is_no_config_yet()
    {
        using var host = CreateHost();

        await host.StartAsync();

        host.Services.GetRequiredService<LogBuffer>().Snapshot().Single(entry => entry.Message.Contains("TV Game Mode started")).Message.ShouldContain("FirstRun");
    }

    private IHost CreateHost() =>
        AppHostFactory.Create([$"--{AppDirectories.DataKey}={_directory}", $"--{AppDirectories.LogsKey}={_directory}"]);

    private string ReadLogFiles() =>
        string.Concat(Directory.GetFiles(_directory, "*.log").Select(File.ReadAllText));
}
