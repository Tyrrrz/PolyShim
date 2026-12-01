using System.Runtime.CompilerServices;
using AwesomeAssertions;

namespace PolyShim.Tests.Net50;

file static class Initializer
{
    public static bool IsInitialized { get; private set; }

    [ModuleInitializer]
    public static void Initialize() => IsInitialized = true;
}

public class ModuleInitializerAttributeTests
{
    [Test]
    public void Initialization_Test()
    {
        // Assert
        Initializer.IsInitialized.Should().BeTrue();
    }
}
