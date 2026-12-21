using System.Windows;
using System.Windows.Threading;
using Microsoft.Extensions.Logging;

namespace TvGameMode.App.Hosting;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IDisposable
{
    private Application? _application;

    public void Attach(Application application)
    {
        _application = application;
        application.DispatcherUnhandledException += OnDispatcherException;
        AppDomain.CurrentDomain.UnhandledException += OnDomainException;
        TaskScheduler.UnobservedTaskException += OnTaskException;
    }

    public void Report(Exception? exception) =>
        logger.LogError(exception, "Unhandled exception");

    public void Dispose()
    {
        if (_application is not null)
            _application.DispatcherUnhandledException -= OnDispatcherException;

        AppDomain.CurrentDomain.UnhandledException -= OnDomainException;
        TaskScheduler.UnobservedTaskException -= OnTaskException;
    }

    private void OnDispatcherException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        Report(e.Exception);
        e.Handled = true;
    }

    private void OnDomainException(object sender, UnhandledExceptionEventArgs e) =>
        Report(e.ExceptionObject as Exception);

    private void OnTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
    {
        Report(e.Exception);
        e.SetObserved();
    }
}
