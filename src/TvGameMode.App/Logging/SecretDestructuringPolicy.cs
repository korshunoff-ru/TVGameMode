using System.Diagnostics.CodeAnalysis;
using Serilog.Core;
using Serilog.Events;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Security;

namespace TvGameMode.App.Logging;

public sealed class SecretDestructuringPolicy : IDestructuringPolicy
{
    public bool TryDestructure(object value, ILogEventPropertyValueFactory propertyValueFactory, [NotNullWhen(true)] out LogEventPropertyValue? result)
    {
        result = value is Secret or PairingCode ? new ScalarValue(value.ToString()) : null;
        return result is not null;
    }
}
