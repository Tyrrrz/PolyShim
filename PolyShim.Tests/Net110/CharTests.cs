using System;
using AwesomeAssertions;

namespace PolyShim.Tests.Net110;

public class CharTests
{
    [Test]
    public void Equals_Test()
    {
        // Act & assert
        'a'.Equals('a', StringComparison.Ordinal).Should().BeTrue();
        'a'.Equals('A', StringComparison.Ordinal).Should().BeFalse();
        'a'.Equals('A', StringComparison.OrdinalIgnoreCase).Should().BeTrue();
        'a'.Equals('b', StringComparison.OrdinalIgnoreCase).Should().BeFalse();
    }
}
