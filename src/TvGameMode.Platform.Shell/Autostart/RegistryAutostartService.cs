using System.Security;
using Microsoft.Win32;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Platform.Shell.Autostart;

internal sealed class RegistryAutostartService : IAutostartService
{
    private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "TVGameMode";
    private const string MinimizedArgument = "--minimized";

    public bool IsEnabled
    {
        get
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath);
            return key?.GetValue(ValueName) is string;
        }
    }

    public StepResult Configure(bool isEnabled, bool startMinimized)
    {
        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(RunKeyPath);
            Write(key, isEnabled, startMinimized);
            return StepResult.Success;
        }
        catch (Exception exception) when (exception is UnauthorizedAccessException or SecurityException or IOException)
        {
            return StepResult.Failed(new StepFailure(FailureKind.AutostartFailed, exception.Message));
        }
    }

    private static void Write(RegistryKey key, bool isEnabled, bool startMinimized)
    {
        if (isEnabled)
            key.SetValue(ValueName, BuildCommandLine(startMinimized));
        else
            key.DeleteValue(ValueName, throwOnMissingValue: false);
    }

    private static string BuildCommandLine(bool startMinimized)
    {
        var executable = $"\"{Environment.ProcessPath}\"";
        return startMinimized ? $"{executable} {MinimizedArgument}" : executable;
    }
}
