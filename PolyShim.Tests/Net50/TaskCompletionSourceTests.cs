using System;
using System.Threading;
using System.Threading.Tasks;
using AwesomeAssertions;

namespace PolyShim.Tests.Net50;

public class TaskCompletionSourceTests
{
    [Test]
    public async Task SetResult_Test()
    {
        // Arrange
        var tcs = new TaskCompletionSource();

        // Act
        tcs.SetResult();
        await tcs.Task;

        // Assert
        tcs.Task.IsCompletedSuccessfully.Should().BeTrue();
    }

    [Test]
    public async Task SetException_Test()
    {
        // Arrange
        var tcs = new TaskCompletionSource();
        var exception = new InvalidOperationException("Test exception");

        // Act
        tcs.SetException(exception);
        var ex = await Assert.ThrowsExactlyAsync<InvalidOperationException>(async () =>
            await tcs.Task
        );

        // Assert
        tcs.Task.IsFaulted.Should().BeTrue();
        ex.Should().Be(exception);
    }

    [Test]
    public async Task SetCanceled_Test()
    {
        // Arrange
        var tcs = new TaskCompletionSource();

        // Act
        tcs.SetCanceled();
        await Assert.ThrowsAsync<OperationCanceledException>(async () => await tcs.Task);

        // Assert
        tcs.Task.IsCanceled.Should().BeTrue();
    }

    [Test]
    public async Task SetCanceled_WithCancellationToken_Test()
    {
        // Arrange
        var cancellationToken = new CancellationToken(true);
        var tcs = new TaskCompletionSource();

        // Act
        tcs.SetCanceled(cancellationToken);
        await Assert.ThrowsAsync<OperationCanceledException>(async () => await tcs.Task);

        // Assert
        tcs.Task.IsCanceled.Should().BeTrue();
    }

    [Test]
    public void SetCanceled_AlreadyCompleted_Test()
    {
        // Arrange
        var tcs = new TaskCompletionSource();
        tcs.SetResult();

        // Act & Assert
        Assert.ThrowsExactly<InvalidOperationException>(() =>
            tcs.SetCanceled(new CancellationToken(true))
        );
    }

    [Test]
    public void TrySetResult_Test()
    {
        // Arrange
        var tcs = new TaskCompletionSource();

        // Act
        var result = tcs.TrySetResult();

        // Assert
        result.Should().BeTrue();
        tcs.Task.IsCompletedSuccessfully.Should().BeTrue();
    }

    [Test]
    public async Task TrySetException_Test()
    {
        // Arrange
        var tcs = new TaskCompletionSource();
        var exception = new InvalidOperationException("Test exception");

        // Act
        var result = tcs.TrySetException(exception);
        var ex = await Assert.ThrowsExactlyAsync<InvalidOperationException>(async () =>
            await tcs.Task
        );

        // Assert
        result.Should().BeTrue();
        tcs.Task.IsFaulted.Should().BeTrue();
        ex.Should().Be(exception);
    }

    [Test]
    public async Task TrySetCanceled_Test()
    {
        // Arrange
        var tcs = new TaskCompletionSource();

        // Act
        var result = tcs.TrySetCanceled();
        await Assert.ThrowsAsync<OperationCanceledException>(async () => await tcs.Task);

        // Assert
        result.Should().BeTrue();
        tcs.Task.IsCanceled.Should().BeTrue();
    }

    [Test]
    public async Task TrySetCanceled_WithCancellationToken_Test()
    {
        // Arrange
        var cancellationToken = new CancellationToken(true);
        var tcs = new TaskCompletionSource();

        // Act
        var result = tcs.TrySetCanceled(cancellationToken);
        await Assert.ThrowsAsync<OperationCanceledException>(async () => await tcs.Task);

        // Assert
        result.Should().BeTrue();
        tcs.Task.IsCanceled.Should().BeTrue();
    }

    [Test]
    public void TrySetCanceled_AlreadyCompleted_Test()
    {
        // Arrange
        var tcs = new TaskCompletionSource();
        tcs.SetResult();

        // Act
        var result = tcs.TrySetCanceled(new CancellationToken(true));

        // Assert
        result.Should().BeFalse();
    }

    [Test]
    public async Task SetCanceled_Result_Test()
    {
        // Arrange
        var cancellationToken = new CancellationToken(true);
        var tcs = new TaskCompletionSource<int>();

        // Act
        tcs.SetCanceled(cancellationToken);
        var ex = await Assert.ThrowsAsync<OperationCanceledException>(async () => await tcs.Task);

        // Assert
        tcs.Task.IsCanceled.Should().BeTrue();
        ex!.CancellationToken.Should().Be(cancellationToken);
        ex.CancellationToken.IsCancellationRequested.Should().BeTrue();
    }

    [Test]
    public void SetCanceled_Result_AlreadyCompleted_Test()
    {
        // Arrange
        var tcs = new TaskCompletionSource<int>();
        tcs.SetResult(42);

        // Act & assert
        Assert.Throws<InvalidOperationException>(() =>
            tcs.SetCanceled(new CancellationToken(true))
        );
    }
}
