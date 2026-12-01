using System;
using System.Diagnostics;
using AwesomeAssertions;

namespace PolyShim.Tests.Net50;

public class EnvironmentTests
{
    [Test]
    public void ProcessId_Test()
    {
        // Arrange
        using var process = Process.GetCurrentProcess();

        // Act & assert
        Environment.ProcessId.Should().Be(process.Id);
    }
}
