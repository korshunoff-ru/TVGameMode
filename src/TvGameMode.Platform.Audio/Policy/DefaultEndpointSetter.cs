using System.Runtime.InteropServices;
using NAudio.CoreAudioApi;
using TvGameMode.Core.Audio;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Results;

namespace TvGameMode.Platform.Audio.Policy;

internal static class DefaultEndpointSetter
{
    private const int Success = 0;
    private static readonly Guid PolicyConfigClientId = new("870AF99C-171D-4F9E-AF0D-E63DF40C2BC9");

    public static StepResult Set(AudioEndpointId id, AudioRoles roles)
    {
        try
        {
            return SetForEachRole(id, roles);
        }
        catch (COMException exception)
        {
            return Failed($"0x{exception.HResult:X8}");
        }
    }

    private static StepResult SetForEachRole(AudioEndpointId id, AudioRoles roles)
    {
        var policy = (IPolicyConfig)Activator.CreateInstance(Type.GetTypeFromCLSID(PolicyConfigClientId, throwOnError: true)!)!;
        try
        {
            var failed = Expand(roles).Select(role => policy.SetDefaultEndpoint(id.Value, role)).FirstOrDefault(code => code != Success);
            return failed == Success ? StepResult.Success : Failed($"0x{failed:X8}");
        }
        finally
        {
            Marshal.ReleaseComObject(policy);
        }
    }

    private static IEnumerable<Role> Expand(AudioRoles roles)
    {
        if (roles.HasFlag(AudioRoles.Console))
            yield return Role.Console;

        if (roles.HasFlag(AudioRoles.Multimedia))
            yield return Role.Multimedia;

        if (roles.HasFlag(AudioRoles.Communications))
            yield return Role.Communications;
    }

    private static StepResult Failed(string code) =>
        StepResult.Failed(new StepFailure(FailureKind.AudioChangeFailed, $"IPolicyConfig {code}"));
}
