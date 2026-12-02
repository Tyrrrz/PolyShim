using System;
using System.Threading.Tasks;
using AwesomeAssertions;

namespace PolyShim.Tests.NetCore30;

file class AsyncResource : IAsyncDisposable
{
    public bool IsDisposed { get; private set; }

    public ValueTask DisposeAsync()
    {
        IsDisposed = true;
        return default;
    }
}

public class AsyncDisposableTests
{
    [Test]
    public async Task DisposeAsync_Test()
    {
        // Arrange
        var resource = new AsyncResource();

        // Act
        await resource.DisposeAsync();

        // Assert
        resource.IsDisposed.Should().BeTrue();
    }

    [Test]
    public async Task DisposeAsync_AwaitUsing_Test()
    {
        // Arrange
        var resource = new AsyncResource();

        // Act
        await using (resource) { }

        // Assert
        resource.IsDisposed.Should().BeTrue();
    }
}
