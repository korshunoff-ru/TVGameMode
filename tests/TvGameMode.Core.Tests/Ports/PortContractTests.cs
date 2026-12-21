using System.Reflection;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Tests.Support;

namespace TvGameMode.Core.Tests.Ports;

public sealed class PortContractTests
{
    private static readonly string[] PlatformNamespaces = ["System.Windows", "Microsoft.Win32", "Windows.", "System.Drawing"];

    public static TheoryData<Type> PortTypes()
    {
        var data = new TheoryData<Type>();
        foreach (var port in typeof(IFileProbe).Assembly.GetTypes().Where(IsPort))
            data.Add(port);

        return data;
    }

    [Theory]
    [MemberData(nameof(PortTypes))]
    public void Every_port_has_a_fake_in_the_test_project(Type port) =>
        typeof(FakeFileProbe).Assembly.GetTypes().Any(type => type.IsClass && port.IsAssignableFrom(type)).ShouldBeTrue();

    [Theory]
    [MemberData(nameof(PortTypes))]
    public void Async_methods_end_with_async_and_take_cancellation_token_last(Type port)
    {
        foreach (var method in AsyncMethods(port))
        {
            method.Name.ShouldEndWith("Async");
            method.GetParameters().Last().ParameterType.ShouldBe(typeof(CancellationToken));
        }
    }

    [Theory]
    [MemberData(nameof(PortTypes))]
    public void Ports_do_not_expose_windows_types(Type port)
    {
        foreach (var type in SignatureTypes(port))
            PlatformNamespaces.ShouldNotContain(prefix => (type.Namespace ?? string.Empty).StartsWith(prefix, StringComparison.Ordinal));
    }

    private static bool IsPort(Type type) => type.IsInterface && type.Namespace == typeof(IFileProbe).Namespace;

    private static IEnumerable<MethodInfo> AsyncMethods(Type port) =>
        port.GetMethods().Where(method => typeof(Task).IsAssignableFrom(method.ReturnType));

    private static IEnumerable<Type> SignatureTypes(Type port) =>
        port.GetMethods()
            .SelectMany(method => method.GetParameters().Select(parameter => parameter.ParameterType).Append(method.ReturnType))
            .Concat(port.GetProperties().Select(property => property.PropertyType))
            .SelectMany(Unwrap);

    private static IEnumerable<Type> Unwrap(Type type) =>
        type.IsGenericType ? type.GetGenericArguments().SelectMany(Unwrap).Append(type) : [type];
}
