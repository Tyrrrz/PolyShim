using System;
using System.Collections.Generic;
using AwesomeAssertions;

namespace PolyShim.Tests.NetCore20;

public class SortedSetTests
{
    [Test]
    public void TryGetValue_Test()
    {
        // Arrange
        var set = new SortedSet<string> { "apple", "banana", "cherry" };

        // Act
        var result = set.TryGetValue("banana", out var actualValue);

        // Assert
        result.Should().BeTrue();
        actualValue.Should().Be("banana");
    }

    [Test]
    public void TryGetValue_NotFound_Test()
    {
        // Arrange
        var set = new SortedSet<string> { "apple", "banana", "cherry" };

        // Act
        var result = set.TryGetValue("orange", out var actualValue);

        // Assert
        result.Should().BeFalse();
        actualValue.Should().BeNull();
    }

    [Test]
    public void TryGetValue_CustomComparer_Test()
    {
        // Arrange
        var set = new SortedSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "apple",
            "banana",
            "cherry",
        };

        // Act
        var result = set.TryGetValue("BANANA", out var actualValue);

        // Assert
        result.Should().BeTrue();
        actualValue.Should().Be("banana");
    }
}
