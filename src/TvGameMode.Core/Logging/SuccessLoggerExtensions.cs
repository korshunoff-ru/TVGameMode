using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Logging;

namespace TvGameMode.Core.Logging;

public static class SuccessLoggerExtensions
{
    [SuppressMessage("Usage", "CA2254", Justification = "The template is supplied by the caller as a constant")]
    public static void LogSuccess(this ILogger logger, string message, params object?[] arguments)
    {
        var outcome = new Dictionary<string, object> { [LogOutcome.PropertyName] = LogOutcome.Success };
        using (logger.BeginScope(outcome))
            logger.LogInformation(message, arguments);
    }
}
