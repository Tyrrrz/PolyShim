using System.Runtime.CompilerServices;
using AwesomeAssertions;
using Xunit;

namespace PolyShim.Tests.Net50;

file static class Initializer
{
    public static bool IsInitialized { get; private set; }

#pragma warning disable CA2255
    [ModuleInitializer]
#pragma warning restore CA2255
    public static void Initialize() => IsInitialized = true;
}

public class ModuleInitializerAttributeTests
{
    [Fact]
    public void Initialization_Test()
    {
        // Assert
        Initializer.IsInitialized.Should().BeTrue();
    }
}
