using System;
using System.Reflection;
using System.Runtime.Versioning;
using AwesomeAssertions;
using Assembly = System.Reflection.Assembly;

namespace PolyShim.Tests.NetCore10;

public class AppContextTests
{
    [Test]
    public void TargetFrameworkName_Test()
    {
        // Arrange
        var frameworkName = (Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly())
            .GetCustomAttribute<TargetFrameworkAttribute>()
            ?.FrameworkName;

        // Act & assert
        AppContext.TargetFrameworkName.Should().NotBeNullOrWhiteSpace();
        AppContext.TargetFrameworkName.Should().Be(frameworkName);
    }
}
