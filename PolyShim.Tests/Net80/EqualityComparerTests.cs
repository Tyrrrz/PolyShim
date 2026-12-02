using System;
using System.Collections.Generic;
using AwesomeAssertions;

namespace PolyShim.Tests.Net80;

public class EqualityComparerTests
{
    [Test]
    public void Create_Test()
    {
        // Arrange
        var comparer = EqualityComparer<int>.Create(
            (x, y) => Math.Abs(x) == Math.Abs(y),
            x => Math.Abs(x)
        );

        // Act & Assert
        comparer.Equals(5, 5).Should().BeTrue();
        comparer.Equals(5, -5).Should().BeTrue();
        comparer.Equals(5, 4).Should().BeFalse();
        comparer.GetHashCode(5).Should().Be(comparer.GetHashCode(-5));
    }

    [Test]
    public void Create_NoGetHashCode_Test()
    {
        // Arrange
        var comparer = EqualityComparer<int>.Create((x, y) => Math.Abs(x) == Math.Abs(y));

        // Act & Assert
        comparer.Equals(5, 5).Should().BeTrue();
        comparer.Equals(5, -5).Should().BeTrue();
        comparer.Equals(5, 4).Should().BeFalse();
        Assert.ThrowsExactly<NotSupportedException>(() => comparer.GetHashCode(5));
    }
}
