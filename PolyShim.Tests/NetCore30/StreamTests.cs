using System.IO;
using System.Threading.Tasks;
using AwesomeAssertions;

namespace PolyShim.Tests.NetCore30;

public class StreamTests
{
    [Test]
    public async Task DisposeAsync_Test()
    {
        // Arrange
        using var innerStream = new MemoryStream();

        // Use a buffered stream to ensure flushing data is required
        using var stream = new BufferedStream(innerStream, bufferSize: 4096);
        await stream.WriteAsync(new byte[] { 1, 2, 3, 4, 5 });

        // Act
        await stream.DisposeAsync();

        // Assert
        innerStream.ToArray().Should().Equal(1, 2, 3, 4, 5);
    }
}
