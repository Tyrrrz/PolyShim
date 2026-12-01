using System.Collections.Generic;
using AwesomeAssertions;

namespace PolyShim.Tests.Net60;

public class QueueTests
{
    [Test]
    public void EnsureCapacity_HigherCapacity_Test()
    {
        // Arrange
        var queue = new Queue<int>();
        queue.Enqueue(1);
        queue.Enqueue(2);
        queue.Enqueue(3);

        // Act
        var newCapacity = queue.EnsureCapacity(100);

        // Assert
        newCapacity.Should().BeGreaterThanOrEqualTo(100);
        queue.Should().Equal(1, 2, 3);
    }

    [Test]
    public void EnsureCapacity_LowerCapacity_Test()
    {
        // Arrange
        var queue = new Queue<int>();
        queue.Enqueue(1);
        queue.Enqueue(2);
        queue.Enqueue(3);

        // Act
        var newCapacity = queue.EnsureCapacity(1);

        // Assert
        newCapacity.Should().BeGreaterThanOrEqualTo(queue.Count);
    }
}
