using System;
using System.Diagnostics;
using System.Threading.Tasks;
using AwesomeAssertions;

namespace PolyShim.Tests.Net50;

public class ProcessTests
{
    [Test]
    public async Task WaitForExitAsync_Test()
    {
        // Arrange
        using var process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = OperatingSystem.IsWindows() ? "cmd" : "sh",
                Arguments = OperatingSystem.IsWindows() ? "/c timeout 1" : "-c 'sleep 1'",
                CreateNoWindow = true,
                UseShellExecute = false,
            },
        };

        process.Start();

        // Act
        await process.WaitForExitAsync();

        // Assert
        process.HasExited.Should().BeTrue();
    }
}
