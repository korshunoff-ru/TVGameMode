using Microsoft.Extensions.Logging;
using Serilog.Extensions.Logging;
using TvGameMode.App.Hosting;
using TvGameMode.App.Logging;

namespace TvGameMode.App.Tests.Hosting;

public sealed class GlobalExceptionHandlerTests
{
    [Fact]
    public void Reported_exception_is_logged_as_an_error_and_does_not_escape()
    {
        var buffer = new LogBuffer();
        var serilog = new Serilog.LoggerConfiguration().WriteTo.Sink(buffer).CreateLogger();
        ILoggerFactory factory = new SerilogLoggerFactory(serilog);
        using var handler = new GlobalExceptionHandler(factory.CreateLogger<GlobalExceptionHandler>());

        handler.Report(new InvalidOperationException("boom"));

        buffer.Snapshot().Single().Severity.ShouldBe(LogSeverity.Err);
    }
}
