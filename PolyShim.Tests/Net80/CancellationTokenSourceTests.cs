using System.Threading;
using System.Threading.Tasks;
using AwesomeAssertions;

namespace PolyShim.Tests.Net80;

public class CancellationTokenSourceTests
{
    [Test]
    public async Task CancelAsync_Test()
    {
        // Arrange
        using var cts = new CancellationTokenSource();

        // Act
        await cts.CancelAsync();

        // Assert
        cts.IsCancellationRequested.Should().BeTrue();
    }
}
