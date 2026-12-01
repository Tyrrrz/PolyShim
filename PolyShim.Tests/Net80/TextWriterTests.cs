using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using AwesomeAssertions;

namespace PolyShim.Tests.Net80;

public class TextWriterTests
{
    [Test]
    public async Task FlushAsync_Test()
    {
        // Arrange
        using var stream = new MemoryStream();
        using var writer = new StreamWriter(stream);
        await writer.WriteAsync("Hello");

        // Act
        await writer.FlushAsync(CancellationToken.None);

        // Assert
        stream.ToArray().Should().StartWith("Hello"u8.ToArray());
    }

    [Test]
    public async Task FlushAsync_Cancellation_Test()
    {
        // Arrange
        using var stream = new MemoryStream();
        using var writer = new StreamWriter(stream);
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(async () =>
        {
            await writer.FlushAsync(cts.Token);
        });
    }
}
